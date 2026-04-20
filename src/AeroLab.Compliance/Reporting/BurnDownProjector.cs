namespace AeroLab.Compliance.Reporting;

public static class BurnDownProjector
{
    /// <summary>Linear regression y = a + b t on cumulative usage vs days since period start.</summary>
    public static (double slopePerDay, double intercept, DateTimeOffset? projectedExhaustionUtc)
        ProjectExhaustion(IReadOnlyList<(DateTimeOffset At, double CumulativeHours)> samples, double budgetHours)
    {
        if (samples.Count < 2)
        {
            return (0, 0, null);
        }

        DateTimeOffset t0 = samples[0].At;
        var xs = samples.Select(s => (s.At - t0).TotalDays).ToArray();
        var ys = samples.Select(s => s.CumulativeHours).ToArray();
        double mx = xs.Average();
        double my = ys.Average();
        double sxx = xs.Select(x => (x - mx) * (x - mx)).Sum();
        double sxy = Enumerable.Range(0, xs.Length).Select(i => (xs[i] - mx) * (ys[i] - my)).Sum();
        double b = sxx < 1e-12 ? 0 : sxy / sxx;
        double a = my - b * mx;

        if (b <= 1e-9)
        {
            return (b, a, null);
        }

        double daysToBudget = (budgetHours - a) / b;
        if (daysToBudget < 0 || double.IsNaN(daysToBudget))
        {
            return (b, a, null);
        }

        var exhaust = t0.AddDays(daysToBudget);
        return (b, a, exhaust);
    }
}
