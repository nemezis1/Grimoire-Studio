namespace Grimoire_Studio.Printing;

/// <summary>A sticker with the address of its picture, ready to draw.</summary>
public sealed record PrintPlacedSticker(PrintSticker Sticker, string Url);
