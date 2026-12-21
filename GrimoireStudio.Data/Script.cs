using System.Text.Json.Serialization;

namespace GrimoireStudio.Data;

public sealed record Script
{
    public required string Id { get; init; }
    public required string Name { get; init; }

    /// <summary>Polish name of an official script (e.g. "Esencja Chaosu" for Trouble Brewing); none for the others.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NamePl { get; init; }

    /// <summary>Role ids (base roles or fabled) on this script.</summary>
    public IReadOnlyList<string> Roles { get; init; } = [];

    public bool IsOfficial { get; init; }

    /// <summary>Edition icon name to use instead of <see cref="Id"/>, e.g. "custom".</summary>
    public string CustomIcon { get; init; } = string.Empty;

    /// <summary>Uploaded picture (data URL) shown instead of the edition icon; scripts from the data folder have none.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Image { get; init; }

    /// <summary>The Polish name when there is one, else <see cref="Name"/>.</summary>
    [JsonIgnore]
    public string Title => string.IsNullOrWhiteSpace(NamePl) ? Name : NamePl;

    /// <summary>The original name shown beside <see cref="Title"/>, or null when the script has only one name.</summary>
    [JsonIgnore]
    public string? Subtitle => string.IsNullOrWhiteSpace(NamePl) ? null : Name;

    /// <summary>Both names in one line, for lists and drop-downs: "Esencja Chaosu (Trouble Brewing)".</summary>
    [JsonIgnore]
    public string FullName => Subtitle is null ? Name : $"{Title} ({Subtitle})";

    [JsonIgnore]
    public string IconName => string.IsNullOrWhiteSpace(CustomIcon) ? Id : CustomIcon;
}
