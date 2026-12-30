namespace GrimoireStudio.Data;

/// <summary>
/// What a role does, as short hints for the storyteller: the values of <see cref="Role.StartActions"/>,
/// <see cref="Role.FirstNightActions"/> and <see cref="Role.OtherNightActions"/>. The Blood app reads them to show what to
/// do at each step; the ids match its NightAction names.
/// </summary>
public static class RoleActions
{
    /// <summary>Known action ids with their Polish labels, in the order they are shown and saved.</summary>
    public static readonly IReadOnlyList<(string Id, string Label)> All =
    [
        ("onlyIf", "Tylko pod warunkiem"),
        ("oncePerGame", "Raz na grę"),
        ("mayDecline", "Może odmówić"),
        ("choosesPlayer", "Wybiera gracza"),
        ("choosesCharacter", "Wybiera postać"),
        ("learnsCharacter", "Poznaje postać"),
        ("learnsPlayers", "Poznaje graczy"),
        ("learnsNumber", "Poznaje liczbę"),
        ("learnsYesNo", "Poznaje tak/nie"),
        ("kills", "Ktoś ginie"),
        ("poisons", "Truje"),
        ("makesDrunk", "Upija"),
        ("protects", "Chroni"),
        ("marksPlayer", "Oznacza gracza"),
        ("changesCharacter", "Zmienia postać"),
        ("changesAlignment", "Zmienia drużynę"),
    ];

    public static bool IsKnown(string id) => All.Any(a => a.Id == id);

    /// <summary>The label of an action; an unknown one is shown as written.</summary>
    public static string Label(string id) => All.FirstOrDefault(a => a.Id == id).Label ?? id;

    /// <summary>The actions with one turned on or off, in the fixed order.</summary>
    public static IReadOnlyList<string> Toggle(IReadOnlyList<string> actions, string id)
    {
        var chosen = actions.Contains(id) ? actions.Where(a => a != id) : actions.Append(id);
        return Sorted(chosen);
    }

    public static IReadOnlyList<string> Sorted(IEnumerable<string> actions)
    {
        var chosen = actions.Distinct().ToList();
        return All.Select(a => a.Id).Where(chosen.Contains).Concat(chosen.Where(a => !IsKnown(a))).ToList();
    }

    public static string Describe(IReadOnlyList<string>? actions) => string.Join(" · ", (actions ?? []).Select(Label));
}
