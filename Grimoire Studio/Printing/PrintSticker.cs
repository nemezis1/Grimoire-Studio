namespace Grimoire_Studio.Printing;

/// <summary>A picture put on the printed pages of one script.</summary>
public sealed class PrintSticker
{
    public const string RolePrefix = "role:";
    public const string ImagePrefix = "image:";

    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];

    /// <summary>"role:&lt;role id&gt;" for a role icon, "image:&lt;id&gt;" for an uploaded <see cref="PrintImage"/>.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>A <see cref="PrintPageKind"/>.</summary>
    public string Page { get; set; } = PrintPageKind.All;

    public string Anchor { get; set; } = "top-left";

    public double OffsetX { get; set; }

    public double OffsetY { get; set; }

    /// <summary>Width in millimetres; the height follows the picture.</summary>
    public double Size { get; set; } = 25;

    /// <summary>Degrees clockwise.</summary>
    public double Rotation { get; set; }

    public double Opacity { get; set; } = 1;

    /// <summary>Over the text instead of under it.</summary>
    public bool AboveText { get; set; }

    public bool IsOn(string page) => Page == PrintPageKind.All || Page == page;
}
