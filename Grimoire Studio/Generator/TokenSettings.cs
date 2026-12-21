using System.Text.Json.Serialization;
using GrimoireStudio.Data;

namespace Grimoire_Studio.Generator;

/// <summary>
/// Everything needed to draw one token. Serialized (camelCase) to wwwroot/js/tokenRenderer.js.
/// Pixel values are for a 500 px token; the renderer scales them to the output size.
/// </summary>
public sealed class TokenSettings
{
    public const string PlayerType = "player";
    public const string ReminderType = "reminder";

    /// <summary>Reminder text sits under the icon; for player tokens the same setting moves the curved name.</summary>
    public const double ReminderTextVertical = 0.3;

    /// <summary><see cref="PlayerType"/> (curved name, border, leaves, description) or <see cref="ReminderType"/>.</summary>
    public string TokenType { get; set; } = PlayerType;

    public string Text { get; set; } = string.Empty;
    public string Font { get; set; } = TokenFonts.DefaultLabel;
    public int FontSize { get; set; } = 40;
    public double LetterSpacing { get; set; }
    public double TextVertical { get; set; }
    public string TextColor { get; set; } = "#000000";

    /// <summary>Reminder text along the bottom of the token, like the name of a player token, instead of straight lines.</summary>
    public bool CurvedReminderText { get; set; }

    /// <summary>
    /// Range of <see cref="TextVertical"/> for this token: the curved name or reminder text moves inwards from the
    /// edge (further for reminders, whose picture leaves more room); straight reminder text stays inside the token.
    /// </summary>
    public (double Min, double Max, double Step) TextVerticalRange => IsPlayer
        ? (-1.5, 1, 0.05)
        : CurvedReminderText ? (-2.5, 1, 0.05) : (-0.4, 0.4, 0.01);

    /// <summary>Puts the text where a new token of the current type has it, after the type is switched in the editor.</summary>
    public void ApplyTypeTextPosition() => TextVertical = IsPlayer ? 0 : ReminderTextVertical;

    /// <summary>Brings <see cref="TextVertical"/> into <see cref="TextVerticalRange"/>, e.g. after the text mode changes.</summary>
    public void ClampTextVertical()
    {
        var (min, max, _) = TextVerticalRange;
        TextVertical = Math.Clamp(TextVertical, min, max);
    }

    public string Description { get; set; } = string.Empty;

    /// <summary>Leaves the ability text off player tokens; <see cref="Description"/> is kept for turning it back on.</summary>
    public bool HideDescription { get; set; }

    public string DescriptionFont { get; set; } = TokenFonts.DefaultDescription;
    public int DescriptionFontSize { get; set; } = 25;
    public string DescriptionColor { get; set; } = "#000000";

    /// <summary>Shift (fraction of the radius) from the automatic position below the border and top leaves.</summary>
    public double DescriptionVertical { get; set; }

    /// <summary>Picture in the middle: a role icon URL or an uploaded data URL.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>1 fills the free space between description and name; offsets move it from there.</summary>
    public double ImageScale { get; set; } = 1.0;
    public double ImageVertical { get; set; }
    public double ImageHorizontal { get; set; }

    /// <summary>Custom background of player tokens (data URL); null means the default art.</summary>
    public string? PlayerBackgroundUrl { get; set; }

    /// <summary>Custom background of reminder tokens (data URL); null means the default art.</summary>
    public string? ReminderBackgroundUrl { get; set; }

    /// <summary>Custom background of the current <see cref="TokenType"/>; switching type shows that type's own.</summary>
    [JsonIgnore]
    public string? BackgroundUrl
    {
        get => IsPlayer ? PlayerBackgroundUrl : ReminderBackgroundUrl;
        set
        {
            if (IsPlayer)
            {
                PlayerBackgroundUrl = value;
            }
            else
            {
                ReminderBackgroundUrl = value;
            }
        }
    }

    /// <summary>
    /// Sheets saved before the split had one "backgroundUrl"; it belongs to the saved token's type, which is written
    /// before it.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("backgroundUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    private string? LegacyBackgroundUrl
    {
        get => null;
        set => BackgroundUrl ??= value;
    }

    public string EffectiveBackgroundUrl => BackgroundUrl
        ?? (TokenType == PlayerType ? "Assets/token.png" : "Assets/reminder.png");

    public string BorderColor { get; set; } = "#1E90FF";

    /// <summary>Colour of the right half of the border; null draws a single-colour ring.</summary>
    public string? BorderColor2 { get; set; }
    public int BorderThickness { get; set; } = 20;

    public bool LeafFirstNight { get; set; }
    public bool LeafOtherNights { get; set; }
    public bool LeafSetup { get; set; }
    public bool LeafReminders { get; set; }
    public int LeafReminderCount { get; set; } = 1;
    public double LeafScale { get; set; } = 1.0;

    public const double DefaultPlayerSizeCm = 5.0;
    public const double DefaultReminderSizeCm = 2.5;

    /// <summary>Printed diameter of player tokens; kept separately so switching type restores each size.</summary>
    public double PlayerSizeCm { get; set; } = DefaultPlayerSizeCm;

    /// <summary>Printed diameter of reminder tokens.</summary>
    public double ReminderSizeCm { get; set; } = DefaultReminderSizeCm;

    /// <summary>Printed diameter of the current <see cref="TokenType"/>.</summary>
    public double SizeCm
    {
        get => IsPlayer ? PlayerSizeCm : ReminderSizeCm;
        set
        {
            if (IsPlayer)
            {
                PlayerSizeCm = value;
            }
            else
            {
                ReminderSizeCm = value;
            }
        }
    }

    /// <summary>Print resolution; with <see cref="SizeCm"/> gives the PNG size in pixels.</summary>
    public int Dpi { get; set; } = 300;

    public int ExportPixels => (int)Math.Round(SizeCm / 2.54 * Dpi);

    public bool IsPlayer => TokenType == PlayerType;

    /// <summary>Independent copy; all properties are values or immutable strings.</summary>
    public TokenSettings Clone() => (TokenSettings)MemberwiseClone();

    /// <summary>Fills name, ability, icon and leaf markers from a role (player token).</summary>
    public void ApplyRole(Role role, string? iconUrl)
    {
        TokenType = PlayerType;
        Text = role.NamePl;
        TextVertical = 0;
        Description = role.AbilityPl;
        ImageUrl = iconUrl;
        LeafFirstNight = role.WakesFirstNight;
        LeafOtherNights = role.WakesOtherNights;
        LeafSetup = role.Setup;

        var reminders = role.RemindersPl.Count + role.RemindersGlobalPl.Count;
        LeafReminders = reminders > 0;
        LeafReminderCount = Math.Clamp(reminders, 1, 5);
    }

    public const string EvilBorderColor = "#B22222";

    /// <summary>
    /// Default border for the role's team, in the team colours set on the teams page: good roles take the townsfolk
    /// colour, evil roles the demon colour, travellers half and half; every other team (fabled, local teams) its own
    /// colour.
    /// </summary>
    public void ApplyTeamBorder(GameData data, Role role) =>
        (BorderColor, BorderColor2) = DefaultTeamBorder(data, role.Team);

    /// <summary>The colours <see cref="ApplyTeamBorder"/> gives a token of <paramref name="team"/>.</summary>
    public static (string Color, string? Color2) DefaultTeamBorder(GameData data, string team)
    {
        var good = data.FindTeam(TeamIds.Townsfolk)?.Color ?? "#1E90FF";
        var evil = data.FindTeam(TeamIds.Demon)?.Color ?? EvilBorderColor;

        return team switch
        {
            TeamIds.Townsfolk or TeamIds.Outsider => (good, null),
            TeamIds.Minion or TeamIds.Demon => (evil, null),
            TeamIds.Traveler => (good, evil),
            _ => (data.FindTeam(team)?.Color ?? "#888888", null),
        };
    }

    /// <summary>Switches to a reminder token for one of the role's reminder texts.</summary>
    public void ApplyReminder(Role role, string reminder, string iconUrl)
    {
        TokenType = ReminderType;
        Text = reminder;

        TextVertical = ReminderTextVertical;
        Description = string.Empty;
        ImageUrl = iconUrl;
    }
}
