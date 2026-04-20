namespace AeroLab.Compliance.Rules;

/// <summary>
/// Illustrative sliding-scale allocation vs championship rank (portfolio — not legal advice).
/// Values scale linearly between rank boundaries for interpolation.
/// </summary>
public sealed record AllocationCaps(double WindTunnelHoursPerYear, double CfdMegaAuHoursPerYear);

public static class FiaSlidingScale2026
{
    /// <summary>Constructors rank 1 = championship leader.</summary>
    public static AllocationCaps ForConstructorsRank(int rank)
    {
        rank = Math.Clamp(rank, 1, 10);
        double t = (rank - 1) / 9.0;
        double wtt = Lerp(100, 32, t);
        double cfd = Lerp(920, 360, t);
        return new AllocationCaps(wtt, cfd);
    }

    private static double Lerp(double a, double b, double t) => a + (b - a) * t;
}
