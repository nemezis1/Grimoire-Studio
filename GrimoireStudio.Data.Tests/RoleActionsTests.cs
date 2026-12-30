using GrimoireStudio.Data;

namespace GrimoireStudio.Data.Tests;

public class RoleActionsTests
{
    private static readonly GameData Data = GameData.Load(DataFolder.Path);

    [Fact]
    public void Data_Should_HaveActions_AlsoWithoutWaking()
    {
        var noDashii = Data.FindRole("nodashii")!;

        Assert.False(noDashii.WakesFirstNight);
        Assert.Equal(["poisons"], noDashii.StartActions);
        Assert.Equal(["choosesPlayer", "kills"], noDashii.OtherNightActions);
    }

    [Fact]
    public void Toggle_Should_KeepTheFixedOrder()
    {
        Assert.Equal(["choosesPlayer", "poisons"], RoleActions.Toggle(["poisons"], "choosesPlayer"));
        Assert.Equal(["poisons"], RoleActions.Toggle(["choosesPlayer", "poisons"], "choosesPlayer"));
    }

    [Fact]
    public void ToggleByDay_Should_KeepOneTimeOfUse()
    {
        Assert.Equal(["eachDay", "choosesPlayer"], RoleActions.ToggleByDay(["oncePerGame", "choosesPlayer"], "eachDay"));
        Assert.Equal(["oncePerGame", "choosesPlayer", "kills"], Data.FindRole("slayer")!.DayActions);
    }

    [Fact]
    public void WithRoles_Should_KeepActions_When_TheChangeWasSavedWithoutThem()
    {
        var poisoner = Data.FindRole("poisoner")!;

        var old = Data.WithRoles([poisoner with { AbilityPl = "nowa", FirstNightActions = null, OtherNightActions = null }]);
        var cleared = Data.WithRoles([poisoner with { FirstNightActions = [] }]);

        Assert.Equal(poisoner.FirstNightActions, old.FindRole("poisoner")!.FirstNightActions);
        Assert.Empty(cleared.FindRole("poisoner")!.FirstNightActions!);
    }

    [Fact]
    public void ToJson_Should_LeaveOutEmptyActions()
    {
        var role = Data.FindRole("poisoner")! with { FirstNightActions = [] };

        Assert.DoesNotContain("firstNightActions", DataFiles.ToJson(role));
        Assert.Contains("\"otherNightActions\": [ \"choosesPlayer\", \"poisons\" ]", DataFiles.ToJson(role));
    }

    [Fact]
    public void Validate_Should_ReportUnknownActions()
    {
        var data = Data.WithRoles([Data.FindRole("chef")! with { StartActions = ["dances"], DayActions = ["poisons"] }]);

        Assert.Contains(DataValidator.Validate(data), e => e.Contains("unknown action 'dances'"));
        Assert.Contains(DataValidator.Validate(data), e => e.Contains("unknown action 'poisons'"));
    }
}
