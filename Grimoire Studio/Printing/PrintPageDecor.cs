namespace Grimoire_Studio.Printing;

/// <summary>Everything a printed page draws behind and around its content, resolved to picture URLs.</summary>
public sealed record PrintPageDecor(
    string? PaperUrl,
    double PaperStrength,
    string Frame,
    string FrameColor,
    string Corners,
    double CornerSize,
    IReadOnlyList<PrintPlacedSticker> Stickers,
    string? FrameImage = null,
    string? CornerImage = null,
    string? SelectedSticker = null)
{
    public static readonly PrintPageDecor None = new(null, 1, PrintDecor.NoFrame, PrintDecor.FrameColors[0].Id, PrintCorners.None, PrintCorners.DefaultSize, []);
}
