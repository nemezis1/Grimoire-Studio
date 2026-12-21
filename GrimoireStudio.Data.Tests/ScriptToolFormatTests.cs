using GrimoireStudio.Data;

namespace GrimoireStudio.Data.Tests;

public class ScriptToolFormatTests
{
    private static Role CreateRole(string id, string team = TeamIds.Townsfolk) => new()
    {
        Id = id,
        NameEn = id,
        NamePl = id,
        AbilityEn = "ability",
        AbilityPl = "zdolność",
        Team = team,
    };

    private static readonly GameData Data = new()
    {
        Teams = DataFolder.Teams,
        Roles = [CreateRole("fortuneteller"), CreateRole("chef"), CreateRole("imp", TeamIds.Demon)],
    };

    [Fact]
    public void Import_Should_ReadMetaAndNormalizeIds()
    {
        const string json = """[{"id": "_meta", "name": "Mój skrypt"}, "fortune_teller", {"id": "chef"}, "Imp", "chef"]""";

        var result = ScriptToolFormat.Import(json, Data, "moj");

        Assert.Equal("Mój skrypt", result.Script.Name);
        Assert.Equal(["fortuneteller", "chef", "imp"], result.Script.Roles);
        Assert.Empty(result.UnknownRoles);
    }

    [Fact]
    public void Import_Should_ReportUnknownIds()
    {
        var result = ScriptToolFormat.Import("""["chef", "mephit"]""", Data, "x");

        Assert.Equal(["mephit"], result.UnknownRoles);
        Assert.Equal(["chef"], result.Script.Roles);
    }

    [Fact]
    public void Import_Should_CreateHomebrewRoleTeamAndJinx()
    {
        const string json = """
            [{"id": "big_wig", "name": "Big Wig", "team": "homebrew", "ability": "Does things.", "firstNight": 12.4,
              "reminders": ["Wig"], "setup": true, "jinxes": [{"id": "chef", "reason": "Because."}]},
             {"id": "hermit", "name": "Hermit", "team": "traveller", "ability": "Hides."}]
            """;

        var result = ScriptToolFormat.Import(json, Data, "x");

        var wig = result.NewRoles[0];
        Assert.Equal(("bigwig", "Big Wig", "homebrew", 12, true), (wig.Id, wig.NamePl, wig.Team, wig.FirstNight, wig.Setup));
        Assert.Equal(["Wig"], wig.RemindersPl);
        Assert.Equal(TeamIds.Traveler, result.NewRoles[1].Team);
        Assert.Equal("homebrew", Assert.Single(result.NewTeams).Id);
        Assert.Equal("bigwig/chef", Assert.Single(result.NewJinxes).Key);
    }

    [Fact]
    public void Import_Should_KeepTheLogoAndHomebrewImages_When_TheFileHasThem()
    {
        const string json = """
            [{"id": "_meta", "name": "Z logo", "logo": " https://example.com/logo.png "},
             {"id": "big_wig", "name": "Big Wig", "team": "townsfolk", "image": ["https://example.com/wig.png", "https://example.com/wig-evil.png"]},
             {"id": "hermit", "name": "Hermit", "team": "outsider", "image": "javascript:alert(1)"},
             "chef"]
            """;

        var result = ScriptToolFormat.Import(json, Data, "x");

        Assert.Equal("https://example.com/logo.png", result.LogoUrl);
        Assert.Equal("https://example.com/wig.png", result.RoleImageUrls["bigwig"]);
        Assert.False(result.RoleImageUrls.ContainsKey("hermit"));
    }

    [Fact]
    public void Import_Should_HaveNoLogo_When_TheMetaHasNone()
    {
        var result = ScriptToolFormat.Import("""[{"id": "_meta", "name": "Bez"}, "chef"]""", Data, "x");

        Assert.Null(result.LogoUrl);
        Assert.Empty(result.RoleImageUrls);
    }

    [Fact]
    public void Export_Should_WriteTheLogoAndLocalRoleIcons_When_TheyAreSet()
    {
        var local = CreateRole("bigwig") with { NameEn = "Big Wig" };
        var data = Data.WithRoles([local]);
        var script = new Script { Id = "x", Name = "X", Roles = ["chef", "bigwig"], Image = "data:image/png;base64,AAAA" };

        var json = ScriptToolFormat.Export(script, data, Data, id => id == "bigwig" ? "https://example.com/wig.png" : "data:unused");
        var back = ScriptToolFormat.Import(json, Data, "x");

        Assert.Equal("data:image/png;base64,AAAA", back.LogoUrl);
        Assert.Equal("https://example.com/wig.png", back.RoleImageUrls["bigwig"]);
        Assert.DoesNotContain("data:unused", json);
    }

    [Fact]
    public void Export_Should_LeaveOutTheLogo_When_TheScriptHasNoPicture()
    {
        var json = ScriptToolFormat.Export(new Script { Id = "x", Name = "X", Roles = ["chef"] }, Data, Data);

        Assert.DoesNotContain("logo", json);
        Assert.DoesNotContain("image", json);
    }

    [Fact]
    public void Import_Should_Throw_When_NotAnArray()
    {
        Assert.Throws<FormatException>(() => ScriptToolFormat.Import("""{"id": "chef"}""", Data, "x"));
        Assert.Throws<FormatException>(() => ScriptToolFormat.Import("not json", Data, "x"));
    }

    [Fact]
    public void Export_Should_WriteIdsAndFullLocalRoles()
    {
        var local = CreateRole("bigwig") with { NameEn = "Big Wig" };
        var data = Data.WithRoles([local]);
        var script = new Script { Id = "x", Name = "X", Roles = ["chef", "bigwig"] };

        var json = ScriptToolFormat.Export(script, data, Data);
        var back = ScriptToolFormat.Import(json, Data, "x");

        Assert.Equal("X", back.Script.Name);
        Assert.Equal(["chef", "bigwig"], back.Script.Roles);
        Assert.Equal("Big Wig", Assert.Single(back.NewRoles).NameEn);
    }
    [Fact]
    public void Export_Should_UseTheEnglishName_And_ImportShouldKeepItAsTheOnlyName()
    {
        var script = new Script { Id = "tb2", Name = "Trouble Brewing", NamePl = "Esencja Chaosu", Roles = ["chef"] };

        var json = ScriptToolFormat.Export(script, Data, Data);
        var back = ScriptToolFormat.Import(json, Data, "tb2");

        Assert.Contains("\"Trouble Brewing\"", json);
        Assert.DoesNotContain("Esencja", json);
        Assert.Equal("Trouble Brewing", back.Script.Name);
        Assert.Null(back.Script.NamePl);
    }

    [Theory]
    [InlineData("Esencja Chaosu", "Trouble Brewing", "Trouble Brewing", "Esencja Chaosu")]
    [InlineData("Lament Dusz", "", "Lament Dusz", null)]
    [InlineData("", "Trouble Brewing", "Trouble Brewing", null)]
    [InlineData(" Sekty ", "Sekty", "Sekty", null)]
    public void ScriptNames_Should_KeepTheEnglishNameForScriptTool(string polish, string english, string name, string? namePl)
    {
        Assert.Equal(name, ScriptNames.Original(polish, english));
        Assert.Equal(namePl, ScriptNames.Polish(polish, english));
    }
}
