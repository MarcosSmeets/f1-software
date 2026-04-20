using AeroLab.Analysis.Fitting;
using AeroLab.Core.Abstractions;
using AeroLab.Core.Aerodynamics;

namespace AeroLab.Analysis.AeroMaps;

public sealed class AeroMapBuilder : IAeroMapBuilder
{
    public AeroMap Build(Run run, int frontResolution = 41, int rearResolution = 41)
    {
        if (run.Points.Count == 0)
        {
            throw new ArgumentException("Run contains no aero points.", nameof(run));
        }

        var axes = ExtractAxes(run.Points);

        double[] frontAxis = LinSpace(axes.FrontMin, axes.FrontMax, frontResolution);
        double[] rearAxis = LinSpace(axes.RearMin, axes.RearMax, rearResolution);

        double[,,] cl = new double[frontResolution, rearResolution, axes.YawValues.Length];
        double[,,] cd = new double[frontResolution, rearResolution, axes.YawValues.Length];
        double[,,] cop = new double[frontResolution, rearResolution, axes.YawValues.Length];

        for (int k = 0; k < axes.YawValues.Length; k++)
        {
            double yaw = axes.YawValues[k];
            var slice = run.Points
                .Where(p => Math.Abs(p.Yaw.Sideslip.Value - yaw) < 1e-6)
                .ToArray();

            var (clGrid, cdGrid, copGrid) = BuildGridsForSlice(slice, axes.FrontNodes, axes.RearNodes);

            var clInterp = new BicubicGrid(axes.FrontNodes, axes.RearNodes, clGrid);
            var cdInterp = new BicubicGrid(axes.FrontNodes, axes.RearNodes, cdGrid);
            var copInterp = new BicubicGrid(axes.FrontNodes, axes.RearNodes, copGrid);

            for (int i = 0; i < frontResolution; i++)
            {
                for (int j = 0; j < rearResolution; j++)
                {
                    double f = frontAxis[i];
                    double r = rearAxis[j];
                    cl[i, j, k] = clInterp.Interpolate(f, r);
                    cd[i, j, k] = cdInterp.Interpolate(f, r);
                    cop[i, j, k] = copInterp.Interpolate(f, r);
                }
            }
        }

        return new AeroMap(
            SourceRunId: run.Id,
            FrontHeightAxis: frontAxis,
            RearHeightAxis: rearAxis,
            YawAxis: axes.YawValues,
            CL: cl,
            CD: cd,
            CoPx: cop);
    }

    private static (double[,] cl, double[,] cd, double[,] cop) BuildGridsForSlice(
        AeroPoint[] slice,
        double[] frontNodes,
        double[] rearNodes)
    {
        var cl = new double[frontNodes.Length, rearNodes.Length];
        var cd = new double[frontNodes.Length, rearNodes.Length];
        var cop = new double[frontNodes.Length, rearNodes.Length];

        foreach (var point in slice)
        {
            int i = IndexOf(frontNodes, point.Height.Front.Value);
            int j = IndexOf(rearNodes, point.Height.Rear.Value);
            if (i < 0 || j < 0)
            {
                continue;
            }

            cl[i, j] = point.Coeff.CL;
            cd[i, j] = point.Coeff.CD;
            cop[i, j] = point.Coeff.CoPx;
        }

        return (cl, cd, cop);
    }

    private static int IndexOf(double[] nodes, double value)
    {
        for (int i = 0; i < nodes.Length; i++)
        {
            if (Math.Abs(nodes[i] - value) < 1e-6)
            {
                return i;
            }
        }

        return -1;
    }

    private static double[] LinSpace(double min, double max, int count)
    {
        if (count == 1)
        {
            return new[] { (min + max) / 2.0 };
        }

        double step = (max - min) / (count - 1);
        var arr = new double[count];
        for (int i = 0; i < count; i++)
        {
            arr[i] = min + i * step;
        }

        return arr;
    }

    private static Axes ExtractAxes(IReadOnlyList<AeroPoint> points)
    {
        var frontSet = points.Select(p => p.Height.Front.Value).Distinct().OrderBy(v => v).ToArray();
        var rearSet = points.Select(p => p.Height.Rear.Value).Distinct().OrderBy(v => v).ToArray();
        var yawSet = points.Select(p => p.Yaw.Sideslip.Value).Distinct().OrderBy(v => v).ToArray();
        return new Axes(
            FrontNodes: frontSet,
            RearNodes: rearSet,
            YawValues: yawSet,
            FrontMin: frontSet[0],
            FrontMax: frontSet[^1],
            RearMin: rearSet[0],
            RearMax: rearSet[^1]);
    }

    private sealed record Axes(
        double[] FrontNodes,
        double[] RearNodes,
        double[] YawValues,
        double FrontMin,
        double FrontMax,
        double RearMin,
        double RearMax);
}
