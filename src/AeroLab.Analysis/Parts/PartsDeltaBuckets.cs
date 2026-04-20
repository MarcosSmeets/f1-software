using AeroLab.Core.Aerodynamics;

namespace AeroLab.Analysis.Parts;

/// <summary>Buck paired samples by yaw (rounded) for ΔCL / ΔCD breakdown plots.</summary>
public static class PartsDeltaBuckets
{
    public sealed record Bucket(string Label, double MeanDeltaCl, double MeanDeltaCd, int Count);

    public static IReadOnlyList<Bucket> ByYawRounded(Run baseline, Run candidate, int decimals = 1)
    {
        if (baseline.Points.Count != candidate.Points.Count)
        {
            throw new ArgumentException("Runs must align.");
        }

        var dict = new Dictionary<double, List<(double dCl, double dCd)>>();

        for (int i = 0; i < baseline.Points.Count; i++)
        {
            double yaw = baseline.Points[i].Yaw.Sideslip.Value;
            double key = Math.Round(yaw, decimals);
            double dCl = candidate.Points[i].Coeff.CL - baseline.Points[i].Coeff.CL;
            double dCd = candidate.Points[i].Coeff.CD - baseline.Points[i].Coeff.CD;

            if (!dict.TryGetValue(key, out List<(double, double)>? list))
            {
                list = [];
                dict[key] = list;
            }

            list!.Add((dCl, dCd));
        }

        var rows = new List<Bucket>();
        foreach (double yawKey in dict.Keys.OrderBy(y => y))
        {
            var lst = dict[yawKey];
            double mCl = lst.Average(x => x.dCl);
            double mCd = lst.Average(x => x.dCd);
            rows.Add(new Bucket($"β={yawKey:0.0}°", mCl, mCd, lst.Count));
        }

        return rows;
    }
}
