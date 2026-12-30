using System.Text.Json.Serialization;

namespace GrimoireStudio.Data;

/// <summary>
/// A character. JSON shape matches Blood.Core/Data/roles.json so Blood can consume the same files.
/// Properties are declared in the order the data files list them (see <see cref="DataFiles"/>).
/// </summary>
public sealed record Role
{
    public required string Id { get; init; }

    public required string NameEn { get; init; }
    public required string NamePl { get; init; }

    /// <summary>Home script id (tb, bmr, snv) or empty for experimental / other roles.</summary>
    public string Edition { get; init; } = string.Empty;

    /// <summary>
    /// A role released by The Pandemonium Institute; false for homebrew roles made here or imported from a script.
    /// Null only in changes saved before the flag existed: a changed role then keeps the flag of the role it replaces
    /// (see <see cref="GameDataQueries.WithRoles"/>), a new one is not official.
    /// </summary>
    public bool? IsOfficial { get; init; }

    /// <summary>Team id: one of <see cref="TeamIds"/> or a team added locally.</summary>
    public string Team { get; init; } = TeamIds.Townsfolk;

    /// <summary>Position in the first-night order; 0 means the role does not wake.</summary>
    public int FirstNight { get; init; }

    public string FirstNightReminderEn { get; init; } = string.Empty;
    public string FirstNightReminderPl { get; init; } = string.Empty;

    /// <summary>Position in the other-nights order; 0 means the role does not wake.</summary>
    public int OtherNight { get; init; }

    public string OtherNightReminderEn { get; init; } = string.Empty;
    public string OtherNightReminderPl { get; init; } = string.Empty;

    public IReadOnlyList<string> RemindersEn { get; init; } = [];
    public IReadOnlyList<string> RemindersPl { get; init; } = [];

    public IReadOnlyList<string> RemindersGlobalEn { get; init; } = [];
    public IReadOnlyList<string> RemindersGlobalPl { get; init; } = [];

    /// <summary>
    /// What the storyteller sets up for the role before the first night, with nobody woken (ids from <see cref="RoleActions"/>).
    /// Null only in changes saved before actions existed: a changed role then keeps those of the role it replaces
    /// (see <see cref="GameDataQueries.WithRoles"/>).
    /// </summary>
    public IReadOnlyList<string>? StartActions { get; init; }

    /// <summary>What the role does on the first night; also possible for a role that does not wake.</summary>
    public IReadOnlyList<string>? FirstNightActions { get; init; }

    /// <summary>What the role does on the other nights; also possible for a role that does not wake.</summary>
    public IReadOnlyList<string>? OtherNightActions { get; init; }

    /// <summary>What the role can do by day (ids from <see cref="RoleActions.Day"/>).</summary>
    public IReadOnlyList<string>? DayActions { get; init; }

    /// <summary>The role modifies game setup (e.g. Baron changes the outsider count).</summary>
    public bool Setup { get; init; }

    public required string AbilityEn { get; init; }
    public required string AbilityPl { get; init; }

    [JsonIgnore]
    public bool WakesFirstNight => FirstNight > 0;

    [JsonIgnore]
    public bool WakesOtherNights => OtherNight > 0;
}
