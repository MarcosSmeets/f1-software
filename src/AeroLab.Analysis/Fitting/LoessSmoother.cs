namespace AeroLab.Analysis.Fitting;

/// <summary>
/// Local regression (LOESS) with tricube weights and linear local fit (degree 1).
/// </summary>
public sealed class LoessSmoother
{
    private readonly double _span;

    /// <param name="span">Fraction of data used per local fit (0 &lt; span ≤ 1).</param>
    public LoessSmoother(double span = 0.3)
    {
        if (span is <= 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(span));
        }

        _span = span;
    }

    /// <summary>Smooth y(x) at each original x location (ordered x recommended).</summary>
    public double[] Smooth(double[] x, double[] y)
    {
        if (x.Length != y.Length || x.Length == 0)
        {
            throw new ArgumentException("x and y must have the same non-zero length.");
        }

        int n = x.Length;
        var smoothed = new double[n];
        int k = Math.Max(3, (int)Math.Round(_span * n));
        k = Math.Min(k, n);

        var order = Enumerable.Range(0, n).OrderBy(i => x[i]).ToArray();
        var xs = order.Select(i => x[i]).ToArray();
        var ys = order.Select(i => y[i]).ToArray();

        for (int i = 0; i < n; i++)
        {
            double xi = xs[i];
            int lo = 0, hi = n - 1;
            while (hi - lo + 1 > k)
            {
                if (Math.Abs(xs[lo] - xi) > Math.Abs(xs[hi] - xi))
                {
                    lo++;
                }
                else
                {
                    hi--;
                }
            }

            double bandwidth = Math.Max(Math.Abs(xs[hi] - xi), Math.Abs(xs[lo] - xi));
            if (bandwidth < 1e-12)
            {
                bandwidth = 1e-12;
            }

            double sumW = 0, sumWx = 0, sumWy = 0, sumWxx = 0, sumWxy = 0;
            for (int j = lo; j <= hi; j++)
            {
                double u = Math.Abs(xs[j] - xi) / bandwidth;
                double w = u >= 1 ? 0 : Math.Pow(1 - u * u * u, 3);
                sumW += w;
                sumWx += w * xs[j];
                sumWy += w * ys[j];
                sumWxx += w * xs[j] * xs[j];
                sumWxy += w * xs[j] * ys[j];
            }

            double denom = sumW * sumWxx - sumWx * sumWx;
            if (Math.Abs(denom) < 1e-18)
            {
                smoothed[order[i]] = ys[i];
                continue;
            }

            double beta1 = (sumW * sumWxy - sumWx * sumWy) / denom;
            double beta0 = (sumWy - beta1 * sumWx) / sumW;
            smoothed[order[i]] = beta0 + beta1 * xi;
        }

        return smoothed;
    }
}
