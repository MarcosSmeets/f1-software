using AeroLab.Compliance.Rules;

namespace AeroLab.Compliance.Reporting;

public sealed record ComplianceSummary(
    int ConstructorsRank,
    AllocationCaps Caps,
    double WindTunnelUsedHours,
    double CfdMegaAuUsed,
    double WindTunnelPct,
    double CfdMegaAuPct,
    ComplianceAlertLevel Alert);

public enum ComplianceAlertLevel
{
    Ok,
    Warning,
    Critical,
    OverBudget,
}

public static class ComplianceReportBuilder
{
    public static ComplianceSummary Summarize(
        int constructorsRank,
        double wttUsed,
        double cfdUsed)
    {
        AllocationCaps caps = FiaSlidingScale2026.ForConstructorsRank(constructorsRank);
        double wPct = caps.WindTunnelHoursPerYear <= 0 ? 0 : wttUsed / caps.WindTunnelHoursPerYear * 100;
        double cPct = caps.CfdMegaAuHoursPerYear <= 0 ? 0 : cfdUsed / caps.CfdMegaAuHoursPerYear * 100;

        ComplianceAlertLevel alert = ComplianceAlertLevel.Ok;
        double worst = Math.Max(wPct, cPct);
        if (worst >= 100)
        {
            alert = ComplianceAlertLevel.OverBudget;
        }
        else if (worst >= 95)
        {
            alert = ComplianceAlertLevel.Critical;
        }
        else if (worst >= 80)
        {
            alert = ComplianceAlertLevel.Warning;
        }

        return new ComplianceSummary(
            constructorsRank,
            caps,
            wttUsed,
            cfdUsed,
            wPct,
            cPct,
            alert);
    }
}
