namespace GrimoireStudio.Data;

/// <summary>
/// How the two name fields of the script editor are stored: <see cref="Script.Name"/> keeps the English (Script Tool)
/// name when there is one, <see cref="Script.NamePl"/> the Polish name only when it differs from it.
/// </summary>
public static class ScriptNames
{
    /// <summary>The English name, or the Polish one when no English name is given.</summary>
    public static string Original(string? polish, string? english) =>
        string.IsNullOrWhiteSpace(english) ? (polish ?? string.Empty).Trim() : english.Trim();

    /// <summary>The Polish name when both are given and differ; null otherwise (the only name is in Name).</summary>
    public static string? Polish(string? polish, string? english) =>
        string.IsNullOrWhiteSpace(polish) || string.IsNullOrWhiteSpace(english) || polish.Trim() == english.Trim()
            ? null
            : polish.Trim();
}
