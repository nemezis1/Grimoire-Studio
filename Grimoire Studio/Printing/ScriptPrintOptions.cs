namespace Grimoire_Studio.Printing;

/// <summary>Settings of the script printout, remembered in the browser.</summary>
public sealed class ScriptPrintOptions
{
    public const string StorageKey = "grimoire-studio.script-print";

    /// <summary>Bundled calligraphic font of the page titles (wwwroot/Fonts/GreatVibes.ttf).</summary>
    public const string TitleFont = "Great Vibes";

    /// <summary>Font of the page titles (script name).</summary>
    public string TitleFontFamily { get; set; } = TitleFont;

    /// <summary>Font of everything else on the pages; empty is the system font.</summary>
    public string TextFontFamily { get; set; } = string.Empty;

    /// <summary>The chosen fonts, to load before measuring and printing.</summary>
    public string[] Fonts() => new[] { TitleFontFamily, TextFontFamily }.Where(f => f.Length > 0).Distinct().ToArray();

    /// <summary>1 or 2 columns of roles on the character sheet.</summary>
    public int Columns { get; set; } = 2;

    /// <summary>Text size relative to the default; content is still shrunk to fit its page.</summary>
    public double Scale { get; set; } = 1.0;

    /// <summary>Ability in its own column beside a slightly larger icon and name (in one or two columns of roles).</summary>
    public bool AbilityBesideName { get; set; }

    /// <summary>English role names in smaller type next to the Polish ones (under them when the ability is beside).</summary>
    public bool ShowEnglishNames { get; set; }

    /// <summary>Role names on the character sheet in their team's colour.</summary>
    public bool ColoredNames { get; set; }

    /// <summary>Only good and evil colours: outsiders in the townsfolk colour, minions in the demon colour.</summary>
    public bool GoodEvilColors { get; set; }

    /// <summary>Team name written upwards along the left of its roles instead of above them.</summary>
    public bool TeamNameBeside { get; set; }

    public bool ShowPlayerCount { get; set; } = true;

    /// <summary>Second page with travellers, fabled and jinxes (when the script has any).</summary>
    public bool IncludeExtras { get; set; } = true;

    public bool IncludeNightOrder { get; set; } = true;

    public bool NightIncludesTravellers { get; set; } = true;

    /// <summary>Storyteller instructions (night reminders) under each step of the night order.</summary>
    public bool NightShowsReminder { get; set; } = true;

    /// <summary>Role names in the night order in their team's colour.</summary>
    public bool NightColoredNames { get; set; } = true;

    /// <summary>Role ability under the name in the night order.</summary>
    public bool NightShowsAbility { get; set; }

    /// <summary>Minion and demon information steps on the first night.</summary>
    public bool NightShowsEvilInfo { get; set; } = true;

    /// <summary>Other nights printed upside down, so both halves read correctly from opposite sides of a table.</summary>
    public bool FlipOtherNights { get; set; }

    /// <summary>Size of the pages on screen only; printing is always 1:1.</summary>
    public double PreviewZoom { get; set; } = 0.9;
}
