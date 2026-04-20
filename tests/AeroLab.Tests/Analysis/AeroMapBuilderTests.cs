using AeroLab.Analysis.AeroMaps;
using AeroLab.Analysis.Fitting;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using AeroLab.Data.Synthetic;

namespace AeroLab.Tests.Analysis;

public class AeroMapBuilderTests
{
    [Fact]
    public void Build_ReproducesPorpoisingShape()
    {
        var generator = new SyntheticRunGenerator();
        var plan = new SweepPlan(
            FrontMin: new(10), FrontMax: new(40), FrontSteps: 9,
            RearMin: new(35), RearMax: new(75), RearSteps: 9,
            YawMin: new(0), YawMax: new(0), YawSteps: 1,
            TestSpeed: new(50), ScaleFactor: 0.6);
        var run = generator.Generate(plan, RunSource.Tunnel, seed: 11);

        var builder = new AeroMapBuilder();
        var map = builder.Build(run, frontResolution: 61, rearResolution: 61);

        map.FrontHeightAxis.Length.Should().Be(61);
        map.RearHeightAxis.Length.Should().Be(61);
        map.YawAxis.Length.Should().Be(1);
        map.CL.GetLength(0).Should().Be(61);

        double peak = double.MinValue;
        for (int i = 0; i < 61; i++)
        {
            for (int j = 0; j < 61; j++)
            {
                peak = Math.Max(peak, map.CL[i, j, 0]);
            }
        }

        peak.Should().BeGreaterThan(2.5);
    }

    [Fact]
    public void BilinearGrid_ReproducesNodes()
    {
        var x = new[] { 0.0, 1.0, 2.0 };
        var y = new[] { 0.0, 10.0, 20.0 };
        var f = new double[3, 3]
        {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
        };

        var grid = new BilinearGrid(x, y, f);

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                grid.Interpolate(x[i], y[j]).Should().BeApproximately(f[i, j], 1e-9);
            }
        }
    }

    [Fact]
    public void BilinearGrid_InterpolatesLinearly()
    {
        var x = new[] { 0.0, 1.0 };
        var y = new[] { 0.0, 1.0 };
        var f = new double[2, 2] { { 0, 1 }, { 1, 2 } };
        var grid = new BilinearGrid(x, y, f);

        grid.Interpolate(0.5, 0.5).Should().BeApproximately(1.0, 1e-12);
        grid.Interpolate(0.25, 0.75).Should().BeApproximately(1.0, 1e-12);
    }
}
