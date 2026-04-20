using AeroLab.Core.Aerodynamics;
using MathNet.Numerics.Distributions;

namespace AeroLab.Analysis.Parts;

public sealed record PartEvaluationResult(
    double MeanDeltaCl,
    double StdErr,
    double TValue,
    double PValueTwoSided,
    int PairedSamples);

/// <summary>Paired one-sample t-test on ΔCL (candidate − baseline) at matched mesh points.</summary>
public sealed class PartEvaluator
{
    public PartEvaluationResult Evaluate(Run baseline, Run candidate)
    {
        if (baseline.Points.Count != candidate.Points.Count)
        {
            throw new ArgumentException("Runs must have matching point counts (same sweep).");
        }

        int n = baseline.Points.Count;
        var deltas = new double[n];
        for (int i = 0; i < n; i++)
        {
            deltas[i] = candidate.Points[i].Coeff.CL - baseline.Points[i].Coeff.CL;
        }

        double mean = deltas.Average();
        double variance = n > 1
            ? deltas.Select(d => (d - mean) * (d - mean)).Sum() / (n - 1)
            : 0;
        double stderr = n > 0 ? Math.Sqrt(variance / n) : 0;
        double t = stderr < 1e-18 ? 0 : mean / stderr;
        var st = new StudentT(0, 1, Math.Max(1, n - 1));
        double p = n > 1 ? 2 * (1 - st.CumulativeDistribution(Math.Abs(t))) : 1;

        return new PartEvaluationResult(mean, stderr, t, p, n);
    }
}
