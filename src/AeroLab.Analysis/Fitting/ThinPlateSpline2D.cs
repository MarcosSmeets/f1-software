using MathNet.Numerics.LinearAlgebra;

namespace AeroLab.Analysis.Fitting;

/// <summary>
/// Thin-plate spline R² → R with radial basis φ(r)=r² log(r²); reproduces affine trend exactly at infinity when using proper regularization margin.
/// </summary>
public sealed class ThinPlateSpline2D
{
    private readonly Vector<double> _weights;
    private readonly Vector<double> _affine;
    private readonly double[] _xs;
    private readonly double[] _ys;

    private ThinPlateSpline2D(double[] xs, double[] ys, Vector<double> weights, Vector<double> affine)
    {
        _xs = xs;
        _ys = ys;
        _weights = weights;
        _affine = affine;
    }

    public static ThinPlateSpline2D Fit(double[] x, double[] y, double[] z, double ridge = 1e-10)
    {
        if (x.Length != y.Length || x.Length != z.Length || x.Length < 3)
        {
            throw new ArgumentException("Need at least 3 aligned samples.");
        }

        int n = x.Length;
        var K = Matrix<double>.Build.Dense(n + 3, n + 3);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                double r2 = (x[i] - x[j]) * (x[i] - x[j]) + (y[i] - y[j]) * (y[i] - y[j]);
                K[i, j] = Basis(r2);
            }
        }

        for (int i = 0; i < n; i++)
        {
            K[i, i] += ridge;
            K[n, i] = 1;
            K[n + 1, i] = x[i];
            K[n + 2, i] = y[i];
            K[i, n] = 1;
            K[i, n + 1] = x[i];
            K[i, n + 2] = y[i];
        }

        var rhs = Vector<double>.Build.Dense(n + 3);
        for (int i = 0; i < n; i++)
        {
            rhs[i] = z[i];
        }

        var sol = K.QR().Solve(rhs);
        var w = sol.SubVector(0, n);
        var a = sol.SubVector(n, 3);
        return new ThinPlateSpline2D(x, y, w, a);
    }

    public double Evaluate(double x, double y)
    {
        double s = _affine[0] + _affine[1] * x + _affine[2] * y;
        for (int i = 0; i < _xs.Length; i++)
        {
            double r2 = (x - _xs[i]) * (x - _xs[i]) + (y - _ys[i]) * (y - _ys[i]);
            s += _weights[i] * Basis(r2);
        }

        return s;
    }

    private static double Basis(double r2)
    {
        if (r2 < 1e-24)
        {
            return 0;
        }

        double r = Math.Sqrt(r2);
        return r2 * Math.Log(r2);
    }
}
