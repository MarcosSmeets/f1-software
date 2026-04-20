using MathNet.Numerics.Interpolation;

namespace AeroLab.Analysis.Fitting;

/// <summary>
/// Smooth grid interpolation: natural cubic spline along Y at each column, then cubic spline along X (tensor spline — exact on nodes).
/// </summary>
public sealed class BicubicGrid
{
    private readonly double[] _x;
    private readonly double[] _y;
    private readonly double[,] _f;

    public BicubicGrid(double[] x, double[] y, double[,] f)
    {
        if (f.GetLength(0) != x.Length || f.GetLength(1) != y.Length)
        {
            throw new ArgumentException("Grid dimensions must match axes.");
        }

        if (x.Length < 2 || y.Length < 2)
        {
            throw new ArgumentException("Need at least 2×2 nodes.");
        }

        _x = x;
        _y = y;
        _f = f;
    }

    public double Interpolate(double x, double y)
    {
        double xEval = Math.Clamp(x, _x[0], _x[^1]);
        double yEval = Math.Clamp(y, _y[0], _y[^1]);

        var zx = new double[_x.Length];
        for (int i = 0; i < _x.Length; i++)
        {
            var column = new double[_y.Length];
            for (int j = 0; j < _y.Length; j++)
            {
                column[j] = _f[i, j];
            }

            var splineY = CubicSpline.InterpolateNaturalSorted(_y, column);
            zx[i] = splineY.Interpolate(yEval);
        }

        var splineX = CubicSpline.InterpolateNaturalSorted(_x, zx);
        return splineX.Interpolate(xEval);
    }
}
