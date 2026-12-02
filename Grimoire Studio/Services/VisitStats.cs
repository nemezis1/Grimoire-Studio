namespace Grimoire_Studio.Services;

/// <summary>Visits of the site (Cloudflare Web Analytics) over the last <see cref="Days"/> days.</summary>
public sealed record VisitStats(int Days, VisitStats.Count Total, IReadOnlyList<VisitStats.Day> ByDay, IReadOnlyList<VisitStats.Page> Pages)
{
    /// <summary>Page views (also the app's own page changes) and visits (people coming to the site).</summary>
    public sealed record Count(int Views, int Visits);

    public sealed record Day(DateOnly Date, int Views, int Visits);

    public sealed record Page(string Path, int Views, int Visits);
}
