using Microsoft.AspNetCore.Components;

namespace Grimoire_Studio.Printing;

/// <summary>
/// Corner ornaments of the script printout. Each is drawn once for the top-left corner in a 60 × 60 box and mirrored
/// for the others; it paints in currentColor, so the frame colour applies.
/// </summary>
public static class PrintCorners
{
    public const string None = "none";

    public static readonly IReadOnlyList<PrintChoice> All =
    [
        new(None, "Bez narożników"),
        new("leaf", "Listek"),
        new("flourish", "Zawijasy"),
        new("lily", "Lilia"),
        new("vine", "Pnącze"),
        new("deco", "Art déco"),
        new("brackets", "Kątowniki"),
        new("star", "Gwiazda"),
    ];

    /// <summary>Smallest and largest side of a corner in millimetres.</summary>
    public const double MinSize = 12;

    public const double MaxSize = 40;

    public const double DefaultSize = 20;

    private static readonly Dictionary<string, MarkupString> Shapes = new()
    {
        ["leaf"] = new("""
            <path d="M3 57 V14 Q3 3 14 3 H57" fill="none" stroke="currentColor" stroke-width="1.6" />
            <path d="M9 57 V18 Q9 9 18 9 H57" fill="none" stroke="currentColor" stroke-width="0.6" />
            <path d="M15 30 Q15 15 30 15 Q22 22 15 30 Z" fill="currentColor" />
            <circle cx="21" cy="21" r="1.8" fill="currentColor" />
            """),
        ["flourish"] = new("""
            <g fill="none" stroke="currentColor" stroke-linecap="round">
                <path d="M4 57 V22 C4 11 11 4 22 4 H57" stroke-width="1.4" />
                <path d="M12 44 C12 24 24 12 44 12" stroke-width="0.8" />
                <path d="M44 12 C51 12 53 19 48 20 C45 21 44 17 46.5 16.5" stroke-width="0.9" />
                <path d="M12 44 C12 51 19 53 20 48 C21 45 17 44 16.5 46.5" stroke-width="0.9" />
                <path d="M18 18 C25 11 35 16 31 23 C28 28 21 25 24 21 C25.5 19 28 20 27.5 22" stroke-width="1.1" />
                <path d="M30 30 C34 34 40 32 40 28" stroke-width="0.7" />
            </g>
            """),
        ["lily"] = new("""
            <path d="M3 57 V3 H57" fill="none" stroke="currentColor" stroke-width="1.4" />
            <path d="M8 57 V8 H57" fill="none" stroke="currentColor" stroke-width="0.5" />
            <g fill="currentColor" transform="translate(4 4) rotate(-45 20 20)">
                <path d="M20 3 C25 9 26 16 20 24 C14 16 15 9 20 3 Z" />
                <path d="M21.5 24 C23 15 31 11 35 15.5 C37.5 18.5 35 22.5 31.5 21.5 C33 20 32.5 17.5 30.5 17.5 C26.5 17.5 23.5 21 23 25 Z" />
                <path d="M18.5 24 C17 15 9 11 5 15.5 C2.5 18.5 5 22.5 8.5 21.5 C7 20 7.5 17.5 9.5 17.5 C13.5 17.5 16.5 21 17 25 Z" />
                <rect x="12.5" y="24.5" width="15" height="2.6" rx="1" />
                <path d="M17.5 27.1 C17.5 30 18.5 32 20 34 C21.5 32 22.5 30 22.5 27.1 Z" />
            </g>
            """),
        ["vine"] = new("""
            <path d="M4 57 C6 42 4 30 11 20 C18 10 32 5 57 4" fill="none" stroke="currentColor" stroke-width="1.1" stroke-linecap="round" />
            <g fill="currentColor">
                <ellipse cx="9" cy="44" rx="4.5" ry="1.7" transform="rotate(-70 9 44)" />
                <ellipse cx="4" cy="34" rx="4" ry="1.5" transform="rotate(-115 4 34)" />
                <ellipse cx="13" cy="24" rx="4.5" ry="1.7" transform="rotate(-40 13 24)" />
                <ellipse cx="20" cy="12" rx="4" ry="1.5" transform="rotate(-160 20 12)" />
                <ellipse cx="29" cy="11" rx="4.5" ry="1.7" transform="rotate(-15 29 11)" />
                <ellipse cx="44" cy="3" rx="4" ry="1.5" transform="rotate(-185 44 3)" />
                <circle cx="17" cy="19" r="1.6" />
                <circle cx="20" cy="22" r="1.3" />
                <circle cx="37" cy="7" r="1.3" />
            </g>
            """),
        ["deco"] = new("""
            <g fill="none" stroke="currentColor">
                <path d="M3 57 V3 H57" stroke-width="1.4" />
                <path d="M8 57 V8 H57" stroke-width="0.5" />
                <path d="M13 44 V13 H44" stroke-width="0.9" />
                <path d="M13 26 H26 V13" stroke-width="0.9" />
                <path d="M8 8 L13 13 M18 8 V13 M8 18 H13 M28 8 V13 M8 28 H13" stroke-width="0.5" />
            </g>
            <rect x="16.5" y="16.5" width="6" height="6" transform="rotate(45 19.5 19.5)" fill="currentColor" />
            """),
        ["brackets"] = new("""
            <path d="M3 34 V3 H34" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="square" />
            <path d="M10 22 V10 H22" fill="none" stroke="currentColor" stroke-width="0.8" />
            <circle cx="3" cy="40" r="1.6" fill="currentColor" />
            <circle cx="40" cy="3" r="1.6" fill="currentColor" />
            """),
        ["star"] = new("""
            <path d="M3 57 V3 H57" fill="none" stroke="currentColor" stroke-width="0.8" />
            <circle cx="19" cy="19" r="11" fill="none" stroke="currentColor" stroke-width="0.8" />
            <path d="M19 9 L21.4 16.6 L29 19 L21.4 21.4 L19 29 L16.6 21.4 L9 19 L16.6 16.6 Z" fill="currentColor" />
            <path d="M3 3 L11 11" stroke="currentColor" stroke-width="0.8" />
            <circle cx="34" cy="3" r="1.4" fill="currentColor" />
            <circle cx="3" cy="34" r="1.4" fill="currentColor" />
            """),
    };

    public static bool IsCorner(string id) => id != None && Shapes.ContainsKey(id);

    /// <summary>SVG content of a corner (for a 0 0 60 60 view box); empty for none and for an unknown id.</summary>
    public static MarkupString Shape(string id) => Shapes.TryGetValue(id, out var shape) ? shape : default;
}
