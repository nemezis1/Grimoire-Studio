using System.Text.Json;
using Grimoire_Studio.Printing;

namespace GrimoireStudio.App.Tests;

/// <summary>Paper, frame and stickers of the script printout: stored settings and the CSS they become.</summary>
public class PrintDecorTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact]
    public void Deserialize_Should_KeepPlainWhitePages_When_TheSettingsPredateDecorations()
    {
        const string json = """{"columns":1,"titleFontFamily":"Great Vibes"}""";

        var options = JsonSerializer.Deserialize<ScriptPrintOptions>(json, Web)!;

        Assert.Equal(PrintDecor.WhitePaper, options.Paper);
        Assert.Equal(1.0, options.PaperStrength);
        Assert.Equal(PrintDecor.NoFrame, options.Frame);
        Assert.Equal(1, options.Columns);
    }

    [Fact]
    public void PatternFrames_Should_DrawABandOnEveryEdge_When_TheFrameIsAPattern()
    {
        foreach (var frame in PrintDecor.Frames.Where(f => PrintFramePatterns.IsPattern(f.Id)))
        {
            var svg = PrintFramePatterns.Svg(frame.Id).Value;
            foreach (var edge in new[] { "-t)", "-b)", "-l)", "-r)" })
            {
                Assert.Contains("url(#print-frame-" + frame.Id + edge, svg);
            }
        }

        Assert.True(PrintDecor.Frames.Count(f => PrintFramePatterns.IsPattern(f.Id)) >= 10);
        Assert.Equal(string.Empty, PrintFramePatterns.Svg("line").Value ?? string.Empty);
    }

    [Fact]
    public void Upgrade_Should_TurnTheOldCornerFrameIntoLeafCorners()
    {
        var options = JsonSerializer.Deserialize<ScriptPrintOptions>("""{"frame":"corners"}""", Web)!;

        options.Upgrade();

        Assert.Equal(PrintDecor.NoFrame, options.Frame);
        Assert.Equal("leaf", options.Corners);
        Assert.True(PrintDecor.IsFramed(options.Frame, options.Corners));
    }

    [Fact]
    public void Corners_Should_HaveAShapeForEveryChoice()
    {
        foreach (var corner in PrintCorners.All.Where(c => c.Id is not (PrintCorners.None or PrintCorners.Custom)))
        {
            Assert.True(PrintCorners.IsCorner(corner.Id), corner.Id);
            Assert.StartsWith("<", PrintCorners.Shape(corner.Id).Value.Trim());
        }

        Assert.False(PrintCorners.IsCorner("unknown"));
    }

    [Fact]
    public void ApplyEdit_Should_AddTheMoveAndTurn_And_KeepThemInRange()
    {
        var sticker = new PrintSticker { OffsetX = 10, OffsetY = -5, Size = 25, Rotation = 170 };

        PrintDecor.ApplyEdit(sticker, 4.26, 400, 300, 30);

        Assert.Equal(14.3, sticker.OffsetX);
        Assert.Equal(PrintDecor.MaxOffsetY, sticker.OffsetY);
        Assert.Equal(150, sticker.Size);
        Assert.Equal(-160, sticker.Rotation);
    }

    [Theory]
    [InlineData("parchment", "Assets/paper/parchment.svg")]
    [InlineData(PrintDecor.WhitePaper, null)]
    [InlineData(PrintDecor.CustomPaper, null)]
    [InlineData("../secret", null)]
    public void PaperUrl_Should_PointAtABundledPaper_When_ThePaperIsKnown(string paper, string? expected)
    {
        Assert.Equal(expected, PrintDecor.PaperUrl(paper));
    }

    [Fact]
    public void BundledPapers_Should_HaveTheirPictureInTheSite()
    {
        var assets = Path.Combine(DataFolderHandler.DataPath, "..", "Grimoire Studio", "wwwroot", "Assets", "paper");

        foreach (var url in PrintDecor.Papers.Select(p => PrintDecor.PaperUrl(p.Id)).OfType<string>())
        {
            Assert.True(File.Exists(Path.Combine(assets, Path.GetFileName(url))), url);
        }
    }

    [Theory]
    [InlineData("#6B4A2B", "#6b4a2b")]
    [InlineData("#123", ScriptPrintOptions.DefaultColor)]
    [InlineData("red; background: url(x)", ScriptPrintOptions.DefaultColor)]
    [InlineData(null, ScriptPrintOptions.DefaultColor)]
    public void SafeColor_Should_KeepOnlyFullHexColours_When_ReadFromStorage(string? stored, string expected)
    {
        Assert.Equal(expected, ScriptPrintOptions.SafeColor(stored));
    }

    [Fact]
    public void FrameColor_Should_KeepAnyHexColour_And_FallBackToBlack_When_TheStoredValueIsNotOne()
    {
        Assert.Equal("#7a1f1f", PrintDecor.FrameColor("#7a1f1f"));
        Assert.Equal("#abcdef", PrintDecor.FrameColor("#ABCDEF"));
        Assert.Equal(PrintDecor.FrameColors[0].Id, PrintDecor.FrameColor("red; background: url(x)"));
    }

    [Fact]
    public void StickerStyle_Should_MeasureFromTheCorner_When_AnchoredInACorner()
    {
        var sticker = new PrintSticker { Anchor = "bottom-right", OffsetX = 3, OffsetY = -2, Size = 30, Rotation = 15, Opacity = 0.5 };

        var style = PrintDecor.StickerStyle(sticker);

        Assert.Contains("width: 30mm", style);
        Assert.Contains("right: 5mm", style);
        Assert.Contains("bottom: 10mm", style);
        Assert.Contains("opacity: 0.5", style);
        Assert.Contains("translate(0, 0) rotate(15deg)", style);
    }

    [Fact]
    public void StickerStyle_Should_CentreTheSticker_When_AnchoredInTheMiddle()
    {
        var style = PrintDecor.StickerStyle(new PrintSticker { Anchor = "middle-center", OffsetX = -4.5 });

        Assert.Contains("left: calc(50% + -4.5mm)", style);
        Assert.Contains("top: calc(50% + 0mm)", style);
        Assert.Contains("translate(-50%, -50%)", style);
    }

    [Fact]
    public void StickerStyle_Should_UseTheTopLeftCorner_When_TheAnchorIsUnknown()
    {
        var style = PrintDecor.StickerStyle(new PrintSticker { Anchor = "nowhere" });

        Assert.Contains("left: 8mm", style);
        Assert.Contains("top: 8mm", style);
    }

    [Theory]
    [InlineData(PrintPageKind.All, PrintPageKind.Night, true)]
    [InlineData(PrintPageKind.Roles, PrintPageKind.Roles, true)]
    [InlineData(PrintPageKind.Roles, PrintPageKind.Extras, false)]
    public void IsOn_Should_MatchItsPage_When_PlacedOnOneOrAllPages(string placed, string page, bool expected)
    {
        Assert.Equal(expected, new PrintSticker { Page = placed }.IsOn(page));
    }

    [Fact]
    public void Stickers_Should_SurviveTheRoundTrip_When_SavedAsJson()
    {
        var stickers = new List<PrintSticker> { new() { Source = "role:imp", Anchor = "top-right", AboveText = true } };

        var read = JsonSerializer.Deserialize<List<PrintSticker>>(JsonSerializer.Serialize(stickers, Web), Web)!;

        Assert.Equal("role:imp", read[0].Source);
        Assert.Equal(stickers[0].Id, read[0].Id);
        Assert.True(read[0].AboveText);
    }
}
