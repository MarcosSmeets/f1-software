using AeroLab.Compliance.Ledger;
using AeroLab.Compliance.Reporting;
using AeroLab.Compliance.Rules;

namespace AeroLab.Tests.Compliance;

public class ComplianceLedgerTests
{
    [Fact]
    public void Ledger_SumsRecordedEntries()
    {
        var ledger = new ComplianceLedger();
        ledger.Record(new AtrUsageEntry(DateTimeOffset.UtcNow, 2, 10));
        ledger.Record(new AtrUsageEntry(DateTimeOffset.UtcNow, 3, 5));
        ledger.SumWindTunnelHours().Should().Be(5);
        ledger.SumCfdMegaAuHours().Should().Be(15);
    }

    [Fact]
    public void SlidingScale_LowerRank_HasMoreBudgetThanBackmarker()
    {
        var leader = FiaSlidingScale2026.ForConstructorsRank(1);
        var tenth = FiaSlidingScale2026.ForConstructorsRank(10);
        tenth.WindTunnelHoursPerYear.Should().BeLessThan(leader.WindTunnelHoursPerYear);
        tenth.CfdMegaAuHoursPerYear.Should().BeLessThan(leader.CfdMegaAuHoursPerYear);
    }

    [Fact]
    public void BurnDownProjector_LinearTrend()
    {
        var t0 = DateTimeOffset.UtcNow;
        var samples = new List<(DateTimeOffset At, double CumulativeHours)>
        {
            (t0, 0),
            (t0.AddDays(10), 10),
            (t0.AddDays(20), 20),
        };
        var (slope, _, _) = BurnDownProjector.ProjectExhaustion(samples, budgetHours: 100);
        slope.Should().BeApproximately(1.0, 0.05);
    }

    [Fact]
    public void ComplianceReportBuilder_WarningAbove80()
    {
        var caps = FiaSlidingScale2026.ForConstructorsRank(10);
        double wtt = caps.WindTunnelHoursPerYear * 0.85;
        var sum = ComplianceReportBuilder.Summarize(10, wtt, 0);
        sum.Alert.Should().Be(ComplianceAlertLevel.Warning);
    }
}
