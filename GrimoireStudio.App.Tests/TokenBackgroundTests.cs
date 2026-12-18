using System.Text.Json;
using Grimoire_Studio.Generator;

namespace GrimoireStudio.App.Tests;

/// <summary>Player and reminder tokens keep separate custom backgrounds, in the editor, in presets and on saved sheets.</summary>
public class TokenBackgroundTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact]
    public void BackgroundUrl_Should_BelongToEachType_When_TheTypeIsSwitched()
    {
        var settings = new TokenSettings { BackgroundUrl = "data:player" };

        // The type changes after the background, as in the editor.
        settings.TokenType = TokenSettings.ReminderType;
        Assert.Null(settings.BackgroundUrl);
        Assert.Equal("Assets/reminder.png", settings.EffectiveBackgroundUrl);

        settings.BackgroundUrl = "data:reminder";
        settings.TokenType = TokenSettings.PlayerType;
        Assert.Equal("data:player", settings.EffectiveBackgroundUrl);
    }

    [Fact]
    public void Deserialize_Should_GiveTheOldBackgroundToTheSavedType_When_TheSheetPredatesTheSplit()
    {
        const string json = """{"tokenType":"reminder","text":"Martwy","backgroundUrl":"data:old"}""";

        var settings = JsonSerializer.Deserialize<TokenSettings>(json, Web)!;

        Assert.Equal("data:old", settings.ReminderBackgroundUrl);
        Assert.Null(settings.PlayerBackgroundUrl);
        Assert.DoesNotContain("\"backgroundUrl\"", JsonSerializer.Serialize(settings, Web));
    }

    [Fact]
    public void ApplyTo_Should_RestoreBothBackgrounds_When_ThePresetWasSavedWithBoth()
    {
        var saved = new TokenSettings { PlayerBackgroundUrl = "data:player", ReminderBackgroundUrl = "data:reminder" };
        var preset = JsonSerializer.Deserialize<TokenPreset>(JsonSerializer.Serialize(TokenPreset.From("Oba", saved), Web), Web)!;
        var settings = new TokenSettings();

        preset.ApplyTo(settings);

        Assert.Equal("data:player", settings.PlayerBackgroundUrl);
        Assert.Equal("data:reminder", settings.ReminderBackgroundUrl);
    }

    [Fact]
    public void Deserialize_Should_GiveTheOldBackgroundToThePresetType_When_ThePresetHasOneBackground()
    {
        const string json = """{"name":"Stary","tokenType":"reminder","backgroundUrl":"data:old"}""";

        var preset = JsonSerializer.Deserialize<TokenPreset>(json, Web)!;

        Assert.Equal("data:old", preset.ReminderBackgroundUrl);
        Assert.Null(preset.PlayerBackgroundUrl);
    }
}
