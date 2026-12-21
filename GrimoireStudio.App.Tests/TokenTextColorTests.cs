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
    public void Deserialize_Should_KeepTheDescriptionBlack_When_ThePresetPredatesTheDescriptionColor()
    {
        const string json = """{"name":"Stary","textColor":"#ffffff"}""";

        var preset = JsonSerializer.Deserialize<TokenPreset>(json, Web)!;

        Assert.Equal("#ffffff", preset.TextColor);
        Assert.Equal("#000000", preset.DescriptionColor);
    }
}
