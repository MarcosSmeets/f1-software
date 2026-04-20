namespace AeroLab.Analysis.Statistics;

public static class Regression
{
    /// <summary>Ordinary least squares y ~ a + b x; returns stats vs y (tunnel as x-axis input by caller).</summary>
    public static (double slope, double intercept, double rSquared, double rmse, double mae, double meanBias) FitLine(
        IReadOnlyList<double> x,
        IReadOnlyList<double> y)
    {
        if (x.Count != y.Count || x.Count < 2)
        {
            throw new ArgumentException("Need at least two paired samples.");
        }

        int n = x.Count;
        double mx = x.Average();
        double my = y.Average();
        double sxx = x.Select(v => (v - mx) * (v - mx)).Sum();
        double sxy = Enumerable.Range(0, n).Select(i => (x[i] - mx) * (y[i] - my)).Sum();
        double slope = sxx < 1e-18 ? 0 : sxy / sxx;
        double intercept = my - slope * mx;

        double sse = Enumerable.Range(0, n).Select(i =>
        {
            double pred = intercept + slope * x[i];
            double e = y[i] - pred;
            return e * e;
        }).Sum();

        double sst = Enumerable.Range(0, n).Select(i =>
        {
            double e = y[i] - my;
            return e * e;
        }).Sum();

        double r2 = sst < 1e-18 ? 1 : 1 - sse / sst;
        double rmse = Math.Sqrt(sse / n);
        double mae = Enumerable.Range(0, n).Select(i => Math.Abs(y[i] - (intercept + slope * x[i]))).Average();
        double bias = Enumerable.Range(0, n).Select(i => y[i] - x[i]).Average();

        return (slope, intercept, r2, rmse, mae, bias);
    }
}
