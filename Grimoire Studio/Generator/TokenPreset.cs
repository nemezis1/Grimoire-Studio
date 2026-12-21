using System.Text.Json.Serialization;

namespace Grimoire_Studio.Generator;

/// <summary>
/// Saved look of a token (fonts, sizes, colours, positions, background, print size). Content — text, description,
/// the picture and leaf markers — is not part of a preset, so one preset can be applied to every role.
/// </summary>
public sealed record TokenPreset
{
    public required string Name { get; init; }
    public string TokenType { get; init; } = TokenSettings.PlayerType;

    public string Font { get; init; } = TokenFonts.DefaultLabel;
    public int FontSize { get; init; } = 40;
    public double LetterSpacing { get; init; }
    public double TextVertical { get; init; }
    public string TextColor { get; init; } = "#000000";
    public bool CurvedReminderText { get; init; }

    /// <summary>Player tokens without the ability text.</summary>
    public bool HideDescription { get; init; }
    public string DescriptionFont { get; init; } = TokenFonts.DefaultDescription;
    public int DescriptionFontSize { get; init; } = 25;
    public string DescriptionColor { get; init; } = "#000000";
    public double DescriptionVertical { get; init; }

    public double ImageScale { get; init; } = 1.0;
    public double ImageVertical { get; init; }
    public double ImageHorizontal { get; init; }

    public string BorderColor { get; init; } = "#1E90FF";
    public string? BorderColor2 { get; init; }
    public int BorderThickness { get; init; } = 20;
    public double LeafScale { get; init; } = 1.0;

    /// <summary>Custom background of player tokens (data URL); null keeps the default art. Part of the look, unlike the picture.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PlayerBackgroundUrl { get; init; }

    /// <summary>Custom background of reminder tokens (data URL); null keeps the default art.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReminderBackgroundUrl { get; init; }

    /// <summary>Presets saved with a single background: it belongs to the preset's type, which is written before it.</summary>
    [JsonInclude]
    [JsonPropertyName("backgroundUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    private string? LegacyBackgroundUrl
    {
        get => null;
        init
        {
            if (TokenType == TokenSettings.ReminderType)
            {
                ReminderBackgroundUrl ??= value;
            }
            else
            {
                PlayerBackgroundUrl ??= value;
            }
        }
    }

    public double PlayerSizeCm { get; init; } = TokenSettings.DefaultPlayerSizeCm;
    public double ReminderSizeCm { get; init; } = TokenSettings.DefaultReminderSizeCm;
    public int Dpi { get; init; } = 300;

    /// <summary>
    /// Player tokens only: border by team id, used for each role's token instead of <see cref="BorderColor"/>…;
    /// null when the preset has one border for every team.
    /// </summary>
    public Dictionary<string, TeamBorder>? TeamBorders { get; init; }

    /// <summary>The border this preset gives a token of <paramref name="team"/>, or null to keep the preset's own.</summary>
    public TeamBorder? BorderFor(string team) => TeamBorders?.GetValueOrDefault(team);

    public static TokenPreset From(string name, TokenSettings s, IReadOnlyDictionary<string, TeamBorder>? teamBorders = null) => new()
    {
        Name = name,
        TokenType = s.TokenType,
        Font = s.Font,
        FontSize = s.FontSize,
        LetterSpacing = s.LetterSpacing,
        TextVertical = s.TextVertical,
        TextColor = s.TextColor,
        CurvedReminderText = s.CurvedReminderText,
        HideDescription = s.HideDescription,
        DescriptionFont = s.DescriptionFont,
        DescriptionFontSize = s.DescriptionFontSize,
        DescriptionColor = s.DescriptionColor,
        DescriptionVertical = s.DescriptionVertical,
        ImageScale = s.ImageScale,
        ImageVertical = s.ImageVertical,
        ImageHorizontal = s.ImageHorizontal,
        BorderColor = s.BorderColor,
        BorderColor2 = s.BorderColor2,
        BorderThickness = s.BorderThickness,
        LeafScale = s.LeafScale,
        PlayerBackgroundUrl = s.PlayerBackgroundUrl,
        ReminderBackgroundUrl = s.ReminderBackgroundUrl,
        PlayerSizeCm = s.PlayerSizeCm,
        ReminderSizeCm = s.ReminderSizeCm,
        Dpi = s.Dpi,
        TeamBorders = s.IsPlayer && teamBorders is not null
            ? teamBorders.ToDictionary(b => b.Key, b => b.Value.Clone())
            : null,
    };

    public void ApplyTo(TokenSettings s)
    {
        s.TokenType = TokenType;
        s.Font = Font;
        s.FontSize = FontSize;
        s.LetterSpacing = LetterSpacing;
        s.TextVertical = TextVertical;
        s.TextColor = TextColor;
        s.CurvedReminderText = CurvedReminderText;
        s.HideDescription = HideDescription;
        s.DescriptionFont = DescriptionFont;
        s.DescriptionFontSize = DescriptionFontSize;
        s.DescriptionColor = DescriptionColor;
        s.DescriptionVertical = DescriptionVertical;
        s.ImageScale = ImageScale;
        s.ImageVertical = ImageVertical;
        s.ImageHorizontal = ImageHorizontal;
        s.BorderColor = BorderColor;
        s.BorderColor2 = BorderColor2;
        s.BorderThickness = BorderThickness;
        s.LeafScale = LeafScale;
        s.PlayerBackgroundUrl = PlayerBackgroundUrl;
        s.ReminderBackgroundUrl = ReminderBackgroundUrl;
        s.PlayerSizeCm = PlayerSizeCm;
        s.ReminderSizeCm = ReminderSizeCm;
        s.Dpi = Dpi;
    }
}
