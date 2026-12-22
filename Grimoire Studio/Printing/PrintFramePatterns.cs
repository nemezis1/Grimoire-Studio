using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Components;

namespace Grimoire_Studio.Printing;

/// <summary>
/// Patterned frames of the script printout: a band of a repeated ornament along the page edges, drawn as inline SVG
/// so the frame colour (currentColor) applies. A tile is drawn for the top edge, 15 units high; the side bands turn it.
/// </summary>
public static class PrintFramePatterns
{
    /// <summary>Width of the band in CSS pixels (about 4 mm); the frame's inner line sits at the same distance.</summary>
    public const int Band = 15;

    private sealed record Tile(int Width, string Content);

    private static readonly Dictionary<string, Tile> Tiles = new()
    {
        ["braid"] = new(15, """
            <path d="M0 3.5 C6 3.5 9 11.5 15 11.5 M0 11.5 C6 11.5 9 3.5 15 3.5" fill="none" stroke="currentColor" stroke-width="1.3" />
            """),
        ["meander"] = new(16, """
            <path d="M0 13 H16 M0 2 H16 M2.5 13 V5 H12.5 V10.5 H6 V7.5 H9.5" fill="none" stroke="currentColor" stroke-width="1.1" />
            """),
        ["waves"] = new(16, """
            <path d="M0 9 Q4 2.5 8 9 T16 9" fill="none" stroke="currentColor" stroke-width="1.3" />
            <path d="M0 12.5 Q4 6 8 12.5 T16 12.5" fill="none" stroke="currentColor" stroke-width="0.6" />
            """),
        ["laurel"] = new(14, """
            <path d="M0 7.5 H14" stroke="currentColor" stroke-width="0.6" />
            <ellipse cx="5" cy="4.6" rx="3.4" ry="1.4" transform="rotate(-28 5 4.6)" fill="currentColor" />
            <ellipse cx="5" cy="10.4" rx="3.4" ry="1.4" transform="rotate(28 5 10.4)" fill="currentColor" />
            <circle cx="11" cy="7.5" r="1.1" fill="currentColor" />
            """),
        ["chain"] = new(12, """
            <ellipse cx="6" cy="7.5" rx="4.6" ry="3.2" fill="none" stroke="currentColor" stroke-width="1.1" />
            <ellipse cx="0" cy="7.5" rx="2.6" ry="1.3" fill="none" stroke="currentColor" stroke-width="1.1" />
            <ellipse cx="12" cy="7.5" rx="2.6" ry="1.3" fill="none" stroke="currentColor" stroke-width="1.1" />
            """),
        ["diamonds"] = new(10, """
            <path d="M5 2.5 L9 7.5 L5 12.5 L1 7.5 Z" fill="currentColor" />
            <circle cx="0" cy="7.5" r="0.9" fill="currentColor" />
            <circle cx="10" cy="7.5" r="0.9" fill="currentColor" />
            """),
        ["stars"] = new(15, $"""
            <path d="{Star(7.5, 7.5, 5, 2)}" fill="currentColor" />
            <circle cx="0" cy="7.5" r="0.8" fill="currentColor" />
            <circle cx="15" cy="7.5" r="0.8" fill="currentColor" />
            """),
        ["flowers"] = new(15, """
            <g fill="currentColor">
                <circle cx="7.5" cy="4.8" r="2.2" />
                <circle cx="7.5" cy="10.2" r="2.2" />
                <circle cx="4.8" cy="7.5" r="2.2" />
                <circle cx="10.2" cy="7.5" r="2.2" />
                <circle cx="0" cy="7.5" r="0.8" />
                <circle cx="15" cy="7.5" r="0.8" />
            </g>
            <circle cx="7.5" cy="7.5" r="1.2" fill="#ffffff" />
            """),
        ["goldbraid"] = new(15, """
            <path d="M0 3.5 C6 3.5 9 11.5 15 11.5 M0 11.5 C6 11.5 9 3.5 15 3.5" fill="none" stroke="#b8860b" stroke-width="1.8" />
            <path d="M0 3.5 C6 3.5 9 11.5 15 11.5 M0 11.5 C6 11.5 9 3.5 15 3.5" fill="none" stroke="#f1d27a" stroke-width="0.6" />
            <circle cx="0" cy="7.5" r="1.3" fill="#b3201f" />
            <circle cx="15" cy="7.5" r="1.3" fill="#b3201f" />
            """),
        ["grapes"] = new(16, """
            <path d="M0 9 Q4 5 8 9 T16 9" fill="none" stroke="#5b3a1a" stroke-width="0.8" />
            <ellipse cx="4" cy="4.5" rx="3" ry="1.6" transform="rotate(-20 4 4.5)" fill="#3f7a3a" />
            <g fill="#5b2a86">
                <circle cx="11" cy="10.5" r="1.3" />
                <circle cx="13.4" cy="10.5" r="1.3" />
                <circle cx="12.2" cy="12.6" r="1.3" />
            </g>
            """),
    };

    public static bool IsPattern(string frame) => Tiles.ContainsKey(frame);

    /// <summary>The whole band as an SVG element filling the frame box; empty for a frame that is not a pattern.</summary>
    public static MarkupString Svg(string frame)
    {
        if (!Tiles.TryGetValue(frame, out var tile))
        {
            return default;
        }

        var id = "print-frame-" + frame;
        var w = tile.Width.ToString(CultureInfo.InvariantCulture);
        var b = Band.ToString(CultureInfo.InvariantCulture);
        var inner = "calc(100% - " + (2 * Band).ToString(CultureInfo.InvariantCulture) + "px)";
        var svg = new StringBuilder();
        svg.Append("<svg class=\"print-frame__pattern\" aria-hidden=\"true\"><defs>");

        // One pattern per edge, turned so the top of the tile always faces the paper's edge. Each band sits in its own
        // nested svg placed at its page edge, so the tiles line up with that edge whatever the page size.
        foreach (var (edge, turn) in new[] { ("t", ""), ("b", "scale(1 -1)"), ("l", "rotate(-90)"), ("r", "rotate(90)") })
        {
            svg.Append($"<pattern id=\"{id}-{edge}\" width=\"{w}\" height=\"{b}\" patternUnits=\"userSpaceOnUse\" patternTransform=\"{turn}\">{tile.Content}</pattern>");
        }

        svg.Append("</defs>");
        svg.Append($"<rect x=\"{b}\" y=\"0\" height=\"{b}\" style=\"width: {inner}\" fill=\"url(#{id}-t)\" />");
        svg.Append($"<svg y=\"100%\" overflow=\"visible\"><rect x=\"{b}\" y=\"-{b}\" height=\"{b}\" style=\"width: {inner}\" fill=\"url(#{id}-b)\" /></svg>");
        svg.Append($"<rect x=\"0\" y=\"{b}\" width=\"{b}\" style=\"height: {inner}\" fill=\"url(#{id}-l)\" />");
        svg.Append($"<svg x=\"100%\" overflow=\"visible\"><rect x=\"-{b}\" y=\"{b}\" width=\"{b}\" style=\"height: {inner}\" fill=\"url(#{id}-r)\" /></svg>");

        // A small rosette closes each corner where the bands meet.
        foreach (var (x, y) in new[] { ("0", "0"), ("100%", "0"), ("0", "100%"), ("100%", "100%") })
        {
            var dx = x == "0" ? "0" : "-" + b;
            var dy = y == "0" ? "0" : "-" + b;
            svg.Append($"<svg x=\"{x}\" y=\"{y}\" width=\"{b}\" height=\"{b}\" overflow=\"visible\"><g transform=\"translate({dx} {dy})\">");
            svg.Append("<rect x=\"1.5\" y=\"1.5\" width=\"12\" height=\"12\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"0.8\" />");
            svg.Append($"<path d=\"{Star(7.5, 7.5, 4.5, 1.6, 4)}\" fill=\"currentColor\" />");
            svg.Append("</g></svg>");
        }

        svg.Append("</svg>");
        return new MarkupString(svg.ToString());
    }

    /// <summary>A star path with the given number of points, the first pointing up.</summary>
    private static string Star(double cx, double cy, double outer, double inner, int points = 5)
    {
        var path = new StringBuilder();
        for (var i = 0; i < points * 2; i++)
        {
            var r = i % 2 == 0 ? outer : inner;
            var a = -Math.PI / 2 + i * Math.PI / points;
            path.Append(i == 0 ? 'M' : 'L')
                .Append(Math.Round(cx + r * Math.Cos(a), 2).ToString(CultureInfo.InvariantCulture)).Append(' ')
                .Append(Math.Round(cy + r * Math.Sin(a), 2).ToString(CultureInfo.InvariantCulture)).Append(' ');
        }

        return path.Append('Z').ToString();
    }
}
