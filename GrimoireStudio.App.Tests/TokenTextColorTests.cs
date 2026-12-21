using System.Text.Json;
using Grimoire_Studio.Generator;

namespace GrimoireStudio.App.Tests;

/// <summary>The name and the ability text of a token have their own colours, kept in presets.</summary>
public class TokenTextColorTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact]
    public void ApplyTo_Should_RestoreBothTextColors_When_ThePresetWasSavedWithThem()
    {
        var source = new TokenSettings { TextColor = "#ffffff", DescriptionColor = "#ffd700" };

        var target = new TokenSettings();
        TokenPreset.From("Ciemne", source).ApplyTo(target);

        Assert.Equal("#ffffff", target.TextColor);
        Assert.Equal("#ffd700", target.DescriptionColor);
    }

    [Fact]
    public void ApplyTo_Should_RestoreCurvedReminderText_When_ThePresetWasSavedWithIt()
    {
        var source = new TokenSettings { TokenType = TokenSettings.ReminderType, CurvedReminderText = true };

        var target = new TokenSettings();
        TokenPreset.From("Łuk", source).ApplyTo(target);

        Assert.True(target.CurvedReminderText);
    }

    [Fact]
    public void ClampTextVertical_Should_KeepStraightReminderTextInside_When_TheCurveIsTurnedOff()
    {
        var settings = new TokenSettings { TokenType = TokenSettings.ReminderType, CurvedReminderText = true, TextVertical = -2 };

        settings.CurvedReminderText = false;
        settings.ClampTextVertical();

        Assert.Equal(-0.4, settings.TextVertical);
        Assert.Equal((-2.5, 1, 0.05), new TokenSettings { TokenType = TokenSettings.ReminderType, CurvedReminderText = true }.TextVerticalRange);
    }

    [Fact]
    public void ApplyTypeTextPosition_Should_GiveEachTypeItsDefault_When_TheTypeIsSwitched()
    {
        var settings = new TokenSettings { TextVertical = 0.8 };

        settings.TokenType = TokenSettings.ReminderType;
        settings.ApplyTypeTextPosition();
        Assert.Equal(TokenSettings.ReminderTextVertical, settings.TextVertical);

        settings.TokenType = TokenSettings.PlayerType;
        settings.ApplyTypeTextPosition();
        Assert.Equal(0, settings.TextVertical);
    }

    [Fact]
    public void Deserialize_Should_KeepTheDescriptionBlack_When_ThePresetPredatesTheDescriptionColor()
    {
        const string json = """{"name":"Stary","textColor":"#ffffff"}""";

        var preset = JsonSerializer.Deserialize<TokenPreset>(json, Web)!;

        Assert.Equal("#ffffff", preset.TextColor);
        Assert.Equal("#000000", preset.DescriptionColor);
    }
}
