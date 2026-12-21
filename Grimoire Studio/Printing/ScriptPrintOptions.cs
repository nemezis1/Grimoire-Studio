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

    /// <summary>Default colour of the titles and of the text: near black.</summary>
    public const string DefaultColor = "#111111";

    /// <summary>Colour of the page titles, as #rrggbb.</summary>
    public string TitleColor { get; set; } = DefaultColor;

    /// <summary>Colour of the text that is not in a team colour (headings, descriptions, notes), as #rrggbb.</summary>
    public string TextColor { get; set; } = DefaultColor;

    /// <summary>A #rrggbb colour as it is, anything else as the default, so a stored value never reaches the CSS.</summary>
    public static string SafeColor(string? color) =>
        color is { Length: 7 } && color[0] == '#' && color.Skip(1).All(char.IsAsciiHexDigit) ? color.ToLowerInvariant() : DefaultColor;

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

    /// <summary>English name of the script (Trouble Brewing) in the page titles instead of the Polish one.</summary>
    public bool EnglishTitle { get; set; }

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

    /// <summary>A <see cref="PrintDecor.Papers"/> id: white, a bundled texture or the uploaded picture.</summary>
    public string Paper { get; set; } = PrintDecor.WhitePaper;

    /// <summary>How strongly the paper shows (0 is white, 1 the texture as it is), so text stays readable.</summary>
    public double PaperStrength { get; set; } = 1.0;

    /// <summary>A <see cref="PrintDecor.Frames"/> id.</summary>
    public string Frame { get; set; } = PrintDecor.NoFrame;

    /// <summary>A <see cref="PrintCorners.All"/> id, drawn on its own or over the frame line.</summary>
    public string Corners { get; set; } = PrintCorners.None;

    /// <summary>Side of a corner ornament in millimetres.</summary>
    public double CornerSize { get; set; } = PrintCorners.DefaultSize;

    /// <summary>Settings saved before corners had their own choice kept "corners" as the frame: now the leaf corners.</summary>
    public void Upgrade()
    {
        if (Frame == "corners")
        {
            Frame = PrintDecor.NoFrame;
            Corners = Corners == PrintCorners.None ? "leaf" : Corners;
        }

        CornerSize = Math.Clamp(CornerSize, PrintCorners.MinSize, PrintCorners.MaxSize);
    }

    /// <summary>A <see cref="PrintDecor.FrameColors"/> colour.</summary>
    public string FrameColor { get; set; } = PrintDecor.FrameColors[0].Id;

    /// <summary>Size of the pages on screen only; printing is always 1:1.</summary>
    public double PreviewZoom { get; set; } = 0.9;
}
