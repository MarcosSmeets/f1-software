using AeroLab.Analysis.Statistics;
using AeroLab.Core.Abstractions;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Correlation;

namespace AeroLab.Analysis.Correlation;

public sealed class CorrelationEngine : ICorrelationEngine
{
    public CorrelationReport Correlate(Run tunnel, Run cfd, CorrelationOptions? options = null)
    {
        options ??= new CorrelationOptions();
        var cfdList = cfd.Points.ToList();
        var usedCfd = new HashSet<int>();
        var pairs = new List<PairedSample>();

        foreach (var tp in tunnel.Points)
        {
            int best = -1;
            double bestDist = double.MaxValue;
            for (int i = 0; i < cfdList.Count; i++)
            {
                if (usedCfd.Contains(i))
                {
                    continue;
                }

                var cp = cfdList[i];
                double df = Math.Abs(tp.Height.Front.Value - cp.Height.Front.Value);
                double dr = Math.Abs(tp.Height.Rear.Value - cp.Height.Rear.Value);
                double dy = Math.Abs(tp.Yaw.Sideslip.Value - cp.Yaw.Sideslip.Value);
                if (df > options.HeightToleranceMm || dr > options.HeightToleranceMm || dy > options.YawToleranceDeg)
                {
                    continue;
                }

                double d = df * df + dr * dr + dy * dy;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }

            if (best >= 0)
            {
                usedCfd.Add(best);
                pairs.Add(new PairedSample(tp, cfdList[best]));
            }
        }

        int tunnelUnmatched = tunnel.Points.Count - pairs.Count;
        int cfdUnmatched = cfd.Points.Count - usedCfd.Count;

        if (pairs.Count < 2)
        {
            return new CorrelationReport(
                pairs,
                new RegressionStats(0, 0, 0, 0, 0, 0),
                new RegressionStats(0, 0, 0, 0, 0, 0),
                tunnelUnmatched,
                cfdUnmatched);
        }

        var clT = pairs.Select(p => p.Tunnel.Coeff.CL).ToList();
        var clC = pairs.Select(p => p.Cfd.Coeff.CL).ToList();
        var cdT = pairs.Select(p => p.Tunnel.Coeff.CD).ToList();
        var cdC = pairs.Select(p => p.Cfd.Coeff.CD).ToList();

        var clFit = Regression.FitLine(clT, clC);
        var cdFit = Regression.FitLine(cdT, cdC);

        var clStats = new RegressionStats(
            clFit.rSquared, clFit.rmse, clFit.mae, clFit.meanBias, clFit.slope, clFit.intercept);
        var cdStats = new RegressionStats(
            cdFit.rSquared, cdFit.rmse, cdFit.mae, cdFit.meanBias, cdFit.slope, cdFit.intercept);

        return new CorrelationReport(pairs, clStats, cdStats, tunnelUnmatched, cfdUnmatched);
    }
}
