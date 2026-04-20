namespace AeroLab.Compliance.Ledger;

public sealed record AtrUsageEntry(DateTimeOffset At, double WindTunnelHours, double CfdMegaAuHours);

public sealed class ComplianceLedger
{
    private readonly List<AtrUsageEntry> _entries = [];

    public IReadOnlyList<AtrUsageEntry> Entries => _entries;

    public void Record(AtrUsageEntry entry) => _entries.Add(entry);

    public double SumWindTunnelHours(IEnumerable<AtrUsageEntry>? subset = null)
        => (subset ?? _entries).Sum(e => e.WindTunnelHours);

    public double SumCfdMegaAuHours(IEnumerable<AtrUsageEntry>? subset = null)
        => (subset ?? _entries).Sum(e => e.CfdMegaAuHours);

    public IReadOnlyList<AtrUsageEntry> Since(DateTimeOffset utcFrom) =>
        _entries.Where(e => e.At >= utcFrom).ToList();
}
