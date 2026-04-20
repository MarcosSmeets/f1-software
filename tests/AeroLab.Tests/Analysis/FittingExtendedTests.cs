using AeroLab.Analysis.Fitting;

namespace AeroLab.Tests.Analysis;

public class FittingExtendedTests
{
    [Fact]
    public void BicubicGrid_ReproducesNodes_OnRegularGrid()
    {
        var x = Enumerable.Range(0, 5).Select(i => i * 1.0).ToArray();
        var y = Enumerable.Range(0, 5).Select(j => j * 1.0).ToArray();
        var f = new double[5, 5];
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                f[i, j] = Math.Sin(x[i]) * Math.Cos(y[j]);
            }
        }

        var grid = new BicubicGrid(x, y, f);
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                grid.Interpolate(x[i], y[j]).Should().BeApproximately(f[i, j], 1e-6);
            }
        }
    }

    [Fact]
    public void ThinPlateSpline_ReproducesAffineSurface()
    {
        var xs = new double[] { 0, 1, 0, 1 };
        var ys = new double[] { 0, 0, 1, 1 };
        var zs = xs.Select((x, i) => 1 + 2 * x + 3 * ys[i]).ToArray();
        var tps = ThinPlateSpline2D.Fit(xs, ys, zs);
        for (double x = 0; x <= 1; x += 0.25)
        {
            for (double y = 0; y <= 1; y += 0.25)
            {
                tps.Evaluate(x, y).Should().BeApproximately(1 + 2 * x + 3 * y, 1e-5);
            }
        }
    }

    [Fact]
    public void LoessSmoothsTrend()
    {
        var x = Enumerable.Range(0, 40).Select(i => i * 0.1).ToArray();
        var y = x.Select(v => Math.Sin(v) + (Random.Shared.NextDouble() - 0.5) * 0.05).ToArray();
        var loess = new LoessSmoother(0.5);
        double[] s = loess.Smooth(x, y);
        s.Length.Should().Be(y.Length);
        Math.Abs(s.Average() - y.Average()).Should().BeLessThan(0.15);
    }
}
