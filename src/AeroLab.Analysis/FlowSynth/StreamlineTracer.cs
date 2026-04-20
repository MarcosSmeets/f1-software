namespace AeroLab.Analysis.FlowSynth;

public static class StreamlineTracer
{
    /// <summary>
    /// RK4 integration of dx/dt = V(x) until bounds or max steps.
    /// </summary>
    public static IReadOnlyList<Vec3> TraceForward(
        SyntheticWindField field,
        Vec3 seed,
        double stepSize,
        int maxSteps,
        Func<Vec3, bool>? stopInside = null)
    {
        var pts = new List<Vec3> { seed };
        var pos = seed;
        stopInside ??= _ => true;

        for (int i = 0; i < maxSteps; i++)
        {
            Vec3 k1 = field.Velocity(pos);
            Vec3 k2 = field.Velocity(pos + k1 * (stepSize * 0.5));
            Vec3 k3 = field.Velocity(pos + k2 * (stepSize * 0.5));
            Vec3 k4 = field.Velocity(pos + k3 * stepSize);
            Vec3 delta = (k1 + k2 * 2 + k3 * 2 + k4) * (stepSize / 6.0);
            pos += delta;
            pts.Add(pos);

            if (!stopInside(pos))
            {
                break;
            }

            if (double.IsNaN(pos.X) || pos.LengthSquared > 40000)
            {
                break;
            }
        }

        return pts;
    }

    /// <summary>Seed grid upstream of the vehicle.</summary>
    public static IEnumerable<Vec3> SeedPlane(double yMin, double yMax, int ny, double xStart, double zMin, double zMax, int nz)
    {
        for (int i = 0; i < ny; i++)
        {
            for (int j = 0; j < nz; j++)
            {
                double y = yMin + (yMax - yMin) * i / Math.Max(1, ny - 1);
                double z = zMin + (zMax - zMin) * j / Math.Max(1, nz - 1);
                yield return new Vec3(xStart, y, z);
            }
        }
    }
}
