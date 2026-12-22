using System.Globalization;

namespace Grimoire_Studio.Printing;

/// <summary>Papers, frames and sticker places of the script printout, and the CSS that puts them on a page.</summary>
public static class PrintDecor
{
    public const string WhitePaper = "white";

    /// <summary>The paper is a picture uploaded by the visitor (kept in IndexedDB under <see cref="BackgroundKey"/>).</summary>
    public const string CustomPaper = "custom";

    public const string NoFrame = "none";

    /// <summary>The frame is a picture uploaded by the visitor, stretched over the page (IndexedDB <see cref="FrameImageKey"/>).</summary>
    public const string CustomFrame = "custom";

    /// <summary>IndexedDB: the uploaded frame picture (data URL).</summary>
    public const string FrameImageKey = ScriptPrintOptions.StorageKey + ".frame";

    /// <summary>IndexedDB: the uploaded corner picture (data URL), drawn as the top-left corner and mirrored.</summary>
    public const string CornerImageKey = ScriptPrintOptions.StorageKey + ".corner";

    /// <summary>Longer side of an uploaded frame: A4 height at 200 dpi.</summary>
    public const int FramePixels = 2340;

    /// <summary>Longer side of an uploaded corner: 4 cm at 300 dpi.</summary>
    public const int CornerPixels = 480;

    /// <summary>IndexedDB: the uploaded paper picture (data URL).</summary>
    public const string BackgroundKey = ScriptPrintOptions.StorageKey + ".background";

    /// <summary>IndexedDB: uploaded sticker pictures, shared by all scripts (JSON list of <see cref="PrintImage"/>).</summary>
    public const string ImagesKey = ScriptPrintOptions.StorageKey + ".images";

    /// <summary>Most uploaded sticker pictures kept in the browser.</summary>
    public const int MaxImages = 12;

    /// <summary>Most stickers on one script.</summary>
    public const int MaxStickers = 20;

    /// <summary>Longer side of an uploaded paper: A4 at 300 dpi.</summary>
    public const int BackgroundPixels = 2480;

    /// <summary>Longer side of an uploaded sticker: about 8 cm at 300 dpi.</summary>
    public const int StickerPixels = 1000;

    /// <summary>Largest file the dialog reads; pictures are shrunk before they are stored.</summary>
    public const long MaxUploadBytes = 15 * 1024 * 1024;

    /// <summary>Largest sticker move sideways: enough to cross an A4 page (210 mm) from any anchor.</summary>
    public const double MaxOffsetX = 200;

    /// <summary>Largest sticker move up or down: enough to cross an A4 page (297 mm) from any anchor.</summary>
    public const double MaxOffsetY = 290;

    /// <summary>Distance of a sticker from the page edge before its own offset.</summary>
    public const double EdgeMm = 8;

    public static readonly IReadOnlyList<PrintChoice> Papers =
    [
        new(WhitePaper, "Biały"),
        new("cream", "Kremowy"),
        new("parchment", "Pergamin"),
        new("aged", "Stary papier"),
        new("linen", "Płótno"),
        new(CustomPaper, "Własny obraz"),
    ];

    public static readonly IReadOnlyList<PrintChoice> Frames =
    [
        new(NoFrame, "Bez ramki"),
        new("line", "Cienka linia"),
        new("double", "Podwójna linia"),
        new("thickthin", "Gruba i cienka"),
        new("dotted", "Kropki"),
        new("dashed", "Przerywana"),
        new("ribbon", "Wstęga"),
        new("gold", "Złota (kolorowa)"),
        new("goodevil", "Dobro i zło (kolorowa)"),
        new("teams", "Kolory drużyn (kolorowa)"),
        new("groove", "Rzeźbiona"),
        new("triple", "Potrójna linia"),
        new("stripes", "Ukośne paski"),
        new("checker", "Szachownica"),
        new("pearls", "Perełki"),
        new("zigzag", "Zygzak"),
        new("rainbow", "Tęcza (kolorowa)"),
        new("night", "Noc (kolorowa)"),
        new("blood", "Krew (kolorowa)"),
        new("braid", "Wzór: plecionka"),
        new("meander", "Wzór: meander"),
        new("waves", "Wzór: fale"),
        new("laurel", "Wzór: laur"),
        new("chain", "Wzór: łańcuch"),
        new("diamonds", "Wzór: romby"),
        new("stars", "Wzór: gwiazdki"),
        new("flowers", "Wzór: kwiatki"),
        new("goldbraid", "Wzór: złota plecionka (kolorowa)"),
        new("grapes", "Wzór: winorośl (kolorowa)"),
        new(CustomFrame, "Własny obraz"),
    ];

    public static readonly IReadOnlyList<PrintChoice> FrameColors =
    [
        new("#222222", "Czarny"),
        new("#6b4a2b", "Sepia"),
        new("#7a1f1f", "Bordowy"),
        new("#b8860b", "Złoty"),
        new("#2f6b3a", "Zielony"),
        new("#1f3a6b", "Granatowy"),
        new("#5b2a86", "Fioletowy"),
    ];

    /// <summary>Pages a sticker can go on.</summary>
    public static readonly IReadOnlyList<PrintChoice> StickerPages =
    [
        new(PrintPageKind.All, "Wszystkie strony"),
        new(PrintPageKind.Roles, "Arkusz postaci"),
        new(PrintPageKind.Extras, "Druga strona"),
        new(PrintPageKind.Night, "Kolejność nocy"),
    ];

    public static readonly IReadOnlyList<PrintChoice> Anchors =
    [
        new("top-left", "Lewy górny róg"),
        new("top-center", "Góra, środek"),
        new("top-right", "Prawy górny róg"),
        new("middle-left", "Lewa krawędź"),
        new("middle-center", "Środek strony"),
        new("middle-right", "Prawa krawędź"),
        new("bottom-left", "Lewy dolny róg"),
        new("bottom-center", "Dół, środek"),
        new("bottom-right", "Prawy dolny róg"),
    ];

    /// <summary>localStorage: stickers placed on one script's pages (JSON list of <see cref="PrintSticker"/>).</summary>
    public static string StickersKey(string scriptId) => $"{ScriptPrintOptions.StorageKey}.stickers.{scriptId}";

    /// <summary>Picture of a bundled paper; null for white, for the uploaded one and for an unknown id.</summary>
    public static string? PaperUrl(string paper) =>
        paper != WhitePaper && paper != CustomPaper && Papers.Any(p => p.Id == paper) ? $"Assets/paper/{paper}.svg" : null;

    public static bool IsFrame(string frame) => frame != NoFrame && Frames.Any(f => f.Id == frame);

    /// <summary>A frame line or corner ornaments: the page content moves in from the edge.</summary>
    public static bool IsFramed(string frame, string corners) => IsFrame(frame) || PrintCorners.IsCorner(corners);

    /// <summary>A #rrggbb colour (a listed one or the visitor's own), or the first listed one for anything else, so a stored value never reaches the CSS.</summary>
    public static string FrameColor(string color) =>
        color is { Length: 7 } && color[0] == '#' && color.Skip(1).All(char.IsAsciiHexDigit) ? color.ToLowerInvariant() : FrameColors[0].Id;

    /// <summary>
    /// Position, size, turn and opacity of a sticker on its page. The anchor is a corner, an edge or the middle of the
    /// page; positive offsets move right and down.
    /// </summary>
    public static string StickerStyle(PrintSticker sticker)
    {
        var anchor = Anchors.Any(a => a.Id == sticker.Anchor) ? sticker.Anchor : Anchors[0].Id;
        var parts = anchor.Split('-');
        var css = new List<string> { $"width: {Mm(sticker.Size)}", $"opacity: {Num(Math.Clamp(sticker.Opacity, 0.05, 1))}" };
        var shiftX = "0";
        var shiftY = "0";

        if (parts[1] == "left")
        {
            css.Add($"left: {Mm(EdgeMm + sticker.OffsetX)}");
        }
        else if (parts[1] == "right")
        {
            css.Add($"right: {Mm(EdgeMm - sticker.OffsetX)}");
        }
        else
        {
            css.Add($"left: calc(50% + {Mm(sticker.OffsetX)})");
            shiftX = "-50%";
        }

        if (parts[0] == "top")
        {
            css.Add($"top: {Mm(EdgeMm + sticker.OffsetY)}");
        }
        else if (parts[0] == "bottom")
        {
            css.Add($"bottom: {Mm(EdgeMm - sticker.OffsetY)}");
        }
        else
        {
            css.Add($"top: calc(50% + {Mm(sticker.OffsetY)})");
            shiftY = "-50%";
        }

        css.Add($"transform: translate({shiftX}, {shiftY}) rotate({Num(sticker.Rotation)}deg)");
        return string.Join("; ", css);
    }

    /// <summary>
    /// Adds a move (millimetres right and down), a new width and a turn (degrees) made on the preview, kept within the
    /// ranges of the sliders.
    /// </summary>
    public static void ApplyEdit(PrintSticker sticker, double dx, double dy, double size, double turn)
    {
        sticker.OffsetX = Math.Round(Math.Clamp(sticker.OffsetX + dx, -MaxOffsetX, MaxOffsetX), 1);
        sticker.OffsetY = Math.Round(Math.Clamp(sticker.OffsetY + dy, -MaxOffsetY, MaxOffsetY), 1);
        sticker.Size = Math.Round(Math.Clamp(size, 5, 150), 1);
        var rotation = (sticker.Rotation + turn) % 360;
        rotation = rotation > 180 ? rotation - 360 : rotation <= -180 ? rotation + 360 : rotation;
        sticker.Rotation = Math.Round(rotation, 1);
    }

    private static string Num(double value) => Math.Round(value, 2).ToString(CultureInfo.InvariantCulture);

    private static string Mm(double value) => $"{Num(value)}mm";
}
