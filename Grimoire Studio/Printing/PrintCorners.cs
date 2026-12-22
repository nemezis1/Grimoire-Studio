using Microsoft.AspNetCore.Components;

namespace Grimoire_Studio.Printing;

/// <summary>
/// Corner ornaments of the script printout. Each is drawn once for the top-left corner in a 60 × 60 box and mirrored
/// for the others; it paints in currentColor, so the frame colour applies.
/// </summary>
public static class PrintCorners
{
    public const string None = "none";

    /// <summary>The corner is a picture uploaded by the visitor (IndexedDB <see cref="PrintDecor.CornerImageKey"/>).</summary>
    public const string Custom = "custom";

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
        new("moon", "Księżyc"),
        new("knot", "Węzeł"),
        new("rose", "Róża (kolorowa)"),
        new("gem", "Klejnot (kolorowy)"),
        new("crown", "Korona (kolorowa)"),
        new("web", "Pajęczyna"),
        new("skull", "Czaszka"),
        new("eye", "Oko"),
        new("sun", "Słońce"),
        new("feather", "Pióro"),
        new("dagger", "Sztylet"),
        new("candle", "Świeca (kolorowa)"),
        new("potion", "Eliksir (kolorowy)"),
        new(Custom, "Własny obraz"),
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
        ["moon"] = new("""
            <path d="M3 57 V3 H57" fill="none" stroke="currentColor" stroke-width="0.8" />
            <path d="M28 8 A14 14 0 0 0 28 36 A20 20 0 0 1 28 8 Z" fill="currentColor" />
            <path d="M34 13 L35.2 16.3 L38.5 16.5 L35.9 18.6 L36.8 21.8 L34 20 L31.2 21.8 L32.1 18.6 L29.5 16.5 L32.8 16.3 Z" fill="currentColor" />
            <circle cx="40" cy="27" r="1.3" fill="currentColor" />
            <circle cx="9" cy="44" r="1.3" fill="currentColor" />
            <circle cx="44" cy="9" r="1.3" fill="currentColor" />
            """),
        ["knot"] = new("""
            <g fill="none" stroke="currentColor" stroke-width="1.6">
                <path d="M4 57 V24 M24 4 H57" />
                <path d="M4 24 C4 10 18 6 22 14 C26 22 12 28 8 20 C4 12 14 4 24 4" />
                <path d="M14 34 C8 30 10 22 18 22 C26 22 26 30 22 34 C18 38 30 40 34 34 C38 28 30 22 26 26" stroke-width="1.1" />
                <circle cx="18" cy="18" r="4" stroke-width="0.8" />
            </g>
            """),
        ["rose"] = new("""
            <path d="M4 57 C6 40 8 30 14 22 C20 14 32 8 57 4" fill="none" stroke="#3f7a3a" stroke-width="1.2" />
            <g fill="#4f8f45">
                <ellipse cx="9" cy="40" rx="5" ry="2" transform="rotate(-70 9 40)" />
                <ellipse cx="38" cy="7" rx="5" ry="2" transform="rotate(-15 38 7)" />
                <ellipse cx="26" cy="24" rx="4.5" ry="1.8" transform="rotate(-45 26 24)" />
            </g>
            <circle cx="17" cy="17" r="8" fill="#b3263a" />
            <path d="M17 11 C22 11 23 17 19 19 C15 21 12 17 14 14 C16 12 19 14 18 16" fill="none" stroke="#6e1222" stroke-width="1.1" />
            <path d="M10 20 C12 25 20 26 24 21" fill="none" stroke="#6e1222" stroke-width="0.9" />
            """),
        ["gem"] = new("""
            <path d="M3 57 V3 H57" fill="none" stroke="#b8860b" stroke-width="2" />
            <path d="M8 57 V8 H57" fill="none" stroke="currentColor" stroke-width="0.6" />
            <path d="M8 22 L22 8 M8 36 L36 8" stroke="#b8860b" stroke-width="0.8" />
            <path d="M18 9 L27 18 L18 27 L9 18 Z" fill="#1f5fbf" stroke="#b8860b" stroke-width="1.4" />
            <path d="M18 9 L18 27 M9 18 L27 18" stroke="#ffffff" stroke-width="0.5" opacity="0.6" />
            <circle cx="38" cy="8" r="2" fill="#b3201f" stroke="#b8860b" stroke-width="0.8" />
            <circle cx="8" cy="38" r="2" fill="#b3201f" stroke="#b8860b" stroke-width="0.8" />
            """),
        ["crown"] = new("""
            <path d="M3 57 V3 H57" fill="none" stroke="currentColor" stroke-width="1" />
            <g transform="rotate(-45 20 20)">
                <path d="M9 26 L9 14 L14.5 19 L20 10 L25.5 19 L31 14 L31 26 Z" fill="#d4a017" stroke="#8a6508" stroke-width="0.8" />
                <rect x="9" y="26" width="22" height="3.2" fill="#d4a017" stroke="#8a6508" stroke-width="0.8" />
                <circle cx="20" cy="21" r="1.8" fill="#b3201f" />
                <circle cx="14" cy="22.5" r="1.2" fill="#1f5fbf" />
                <circle cx="26" cy="22.5" r="1.2" fill="#1f5fbf" />
            </g>
            """),
        ["web"] = new("""
            <path d="M3 3 L57 3 M3 3 L52.9 23.7 M3 3 L41.2 41.2 M3 3 L23.7 52.9 M3 3 L3 57" fill="none" stroke="currentColor" stroke-width="0.8" />
            <path d="M13 3 Q11 4.6 12.2 6.8 Q9.8 7.6 10.1 10.1 Q7.6 9.8 6.8 12.2 Q4.6 11 3 13 M22 3 Q18.3 6 20.6 10.3 Q16 11.7 16.4 16.4 Q11.7 16 10.3 20.6 Q6 18.3 3 22 M32 3 Q26.3 7.6 29.8 14.1 Q22.8 16.2 23.5 23.5 Q16.2 22.8 14.1 29.8 Q7.6 26.3 3 32 M43 3 Q35.2 9.4 40 18.3 Q30.3 21.2 31.3 31.3 Q21.2 30.3 18.3 40 Q9.4 35.2 3 43" fill="none" stroke="currentColor" stroke-width="0.6" />
            <path d="M23.5 23.5 V32.5" stroke="currentColor" stroke-width="0.4" />
            <circle cx="23.5" cy="34.5" r="2" fill="currentColor" />
            """),
        ["skull"] = new("""
            <path d="M3 57 V32 M32 3 H57" fill="none" stroke="currentColor" stroke-width="1.2" />
            <path d="M18 5 C9 5 5 11 5 17 C5 21 7 24 10 25 V30 H26 V25 C29 24 31 21 31 17 C31 11 27 5 18 5 Z M11.5 15.5 A3.5 3.5 0 1 0 11.5 22.5 A3.5 3.5 0 1 0 11.5 15.5 Z M24.5 15.5 A3.5 3.5 0 1 0 24.5 22.5 A3.5 3.5 0 1 0 24.5 15.5 Z M18 21 L16 25 H20 Z" fill="currentColor" fill-rule="evenodd" />
            <path d="M14 26 V30 M18 26 V30 M22 26 V30" stroke="#ffffff" stroke-width="0.8" />
            """),
        ["eye"] = new("""
            <path d="M3 57 V30 M30 3 H57" fill="none" stroke="currentColor" stroke-width="1" />
            <path d="M5 19 Q19 5 33 19 Q19 33 5 19 Z" fill="none" stroke="currentColor" stroke-width="1.4" />
            <circle cx="19" cy="19" r="5" fill="currentColor" />
            <circle cx="20.5" cy="17.5" r="1.3" fill="#ffffff" />
            <path d="M19 9 V4 M11 11 L8 7 M27 11 L30 7 M19 29 V34 M11 27 L8 31 M27 27 L30 31" stroke="currentColor" stroke-width="0.9" />
            """),
        ["sun"] = new("""
            <path d="M3 57 V28 M28 3 H57" fill="none" stroke="currentColor" stroke-width="1" />
            <circle cx="16" cy="16" r="6.5" fill="currentColor" />
            <g stroke="currentColor" stroke-width="1.4" stroke-linecap="round">
                <path d="M16 6 V3 M16 26 V29 M6 16 H3 M26 16 H29 M9 9 L6.8 6.8 M23 9 L25.2 6.8 M9 23 L6.8 25.2 M23 23 L25.2 25.2" />
            </g>
            <path d="M34 4 L40 4 M4 34 L4 40" stroke="currentColor" stroke-width="2" />
            """),
        ["feather"] = new("""
            <path d="M3 57 V40 M40 3 H57" fill="none" stroke="currentColor" stroke-width="0.8" />
            <path d="M6 54 C10 36 24 14 52 6 C44 22 28 40 6 54 Z" fill="none" stroke="currentColor" stroke-width="1.1" />
            <path d="M6 54 L44 14" stroke="currentColor" stroke-width="0.9" />
            <path d="M14 41 L20 44 M19 34 L26 37 M25 28 L32 30 M31 22 L38 23 M15 39 L13 32 M21 32 L20 25 M27 26 L27 19 M33 20 L34 13" stroke="currentColor" stroke-width="0.5" />
            """),
        ["dagger"] = new("""
            <path d="M3 57 V44 M44 3 H57" fill="none" stroke="currentColor" stroke-width="0.8" />
            <g transform="rotate(-45 22 22)">
                <path d="M22 0 L25 8 L25 30 L19 30 L19 8 Z" fill="currentColor" />
                <path d="M22 4 V28" stroke="#ffffff" stroke-width="0.5" opacity="0.7" />
                <rect x="13" y="30" width="18" height="3" rx="1.2" fill="currentColor" />
                <rect x="20" y="33" width="4" height="9" fill="currentColor" />
                <circle cx="22" cy="44" r="2.5" fill="currentColor" />
            </g>
            """),
        ["candle"] = new("""
            <path d="M3 57 V30 M30 3 H57" fill="none" stroke="currentColor" stroke-width="1" />
            <ellipse cx="17" cy="33" rx="10" ry="2.5" fill="#8a6508" />
            <rect x="12" y="16" width="10" height="16" rx="1" fill="#f3e6c4" stroke="#8a6508" stroke-width="0.8" />
            <path d="M15 16 Q14 20 15.5 22" fill="none" stroke="#e6d3a3" stroke-width="1.4" />
            <path d="M17 15 V12" stroke="#333333" stroke-width="0.8" />
            <path d="M17 3 C21 8 20 12 17 12.5 C14 12 13 8 17 3 Z" fill="#f39c12" />
            <path d="M17 6.5 C18.8 9 18.3 11 17 11.3 C15.7 11 15.2 9 17 6.5 Z" fill="#f1c40f" />
            """),
        ["potion"] = new("""
            <path d="M3 57 V32 M32 3 H57" fill="none" stroke="currentColor" stroke-width="1" />
            <rect x="15" y="4" width="8" height="4" rx="1" fill="#8b5a2b" />
            <path d="M16 8 H22 V14 C28 16 31 20 31 25 C31 31 26 35 19 35 C12 35 7 31 7 25 C7 20 10 16 16 14 Z" fill="#ffffff" stroke="currentColor" stroke-width="1.1" />
            <path d="M8 25 C11 23 15 27 19 25 C23 23 27 27 30 25 C30 31 25 34 19 34 C13 34 8 31 8 25 Z" fill="#6a2c91" />
            <circle cx="15" cy="29" r="1.3" fill="#c39be0" />
            <circle cx="22" cy="30" r="0.9" fill="#c39be0" />
            <circle cx="19" cy="21" r="0.8" fill="#6a2c91" />
            """),
    };

    /// <summary>A drawn corner or the uploaded picture.</summary>
    public static bool IsCorner(string id) => id == Custom || Shapes.ContainsKey(id);

    /// <summary>SVG content of a corner (for a 0 0 60 60 view box); empty for none and for an unknown id.</summary>
    public static MarkupString Shape(string id) => Shapes.TryGetValue(id, out var shape) ? shape : default;
}
