namespace AeroLab.Analysis.Fitting;

public sealed class BilinearGrid
{
    private readonly double[] _x;
    private readonly double[] _y;
    private readonly double[,] _f;

    public BilinearGrid(double[] x, double[] y, double[,] f)
    {
        if (f.GetLength(0) != x.Length || f.GetLength(1) != y.Length)
        {
            throw new ArgumentException("Dimensions of f must match x and y lengths.");
        }

        _x = x;
        _y = y;
        _f = f;
    }

    public double Interpolate(double x, double y)
    {
        int i = ClampedFloorIndex(_x, x);
        int j = ClampedFloorIndex(_y, y);

        double x0 = _x[i], x1 = _x[i + 1];
        double y0 = _y[j], y1 = _y[j + 1];

        double tx = (x - x0) / (x1 - x0);
        double ty = (y - y0) / (y1 - y0);

        double f00 = _f[i, j];
        double f10 = _f[i + 1, j];
        double f01 = _f[i, j + 1];
        double f11 = _f[i + 1, j + 1];

        double a = f00 * (1 - tx) + f10 * tx;
        double b = f01 * (1 - tx) + f11 * tx;
        return a * (1 - ty) + b * ty;
    }

    private static int ClampedFloorIndex(double[] nodes, double value)
    {
        if (value <= nodes[0])
        {
            return 0;
        }

        if (value >= nodes[^1])
        {
            return nodes.Length - 2;
        }

        int lo = 0, hi = nodes.Length - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) >> 1;
            if (nodes[mid] <= value)
            {
                lo = mid;
            }
            else
            {
                hi = mid;
            }
        }
        return lo;
    }
}
