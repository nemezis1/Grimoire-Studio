namespace Grimoire_Studio.Printing;

/// <summary>A sticker picture uploaded by the visitor; <see cref="Url"/> is a PNG data URL.</summary>
public sealed record PrintImage(string Id, string Name, string Url);
