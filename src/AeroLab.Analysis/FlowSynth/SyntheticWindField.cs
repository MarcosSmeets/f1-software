namespace AeroLab.Analysis.FlowSynth;

/// <summary>
/// Analytic inviscid field (uniform stream + source + mirror for z=0 ground) suitable for illustrative flow lines only.
/// </summary>
public sealed class SyntheticWindField
{
    private readonly double _uInf;
    private readonly double _yawRad;
    private readonly double _stallBlend;

    /// <param name="freestreamMs">Equivalent tunnel speed scale.</param>
    /// <param name="yawDegrees">Sideslip matching aero β.</param>
    /// <param name="stallBlend">0 = attached, 1 = stronger vertical pumping (visual stall).</param>
    public SyntheticWindField(double freestreamMs = 45, double yawDegrees = 0, double stallBlend = 0.35)
    {
        _uInf = freestreamMs;
        _yawRad = yawDegrees * Math.PI / 180.0;
        _stallBlend = Math.Clamp(stallBlend, 0, 1);
    }

    public Vec3 Velocity(Vec3 p)
    {
        double cy = Math.Cos(_yawRad);
        double sy = Math.Sin(_yawRad);
        var uInf = new Vec3(_uInf * cy, _uInf * sy, 0);

        Vec3 v = uInf + RankinePair(p, strength: 18.0, separation: 2.8);
        v += GroundMirror(p, strength: 9.0);

        double stallLift = _stallBlend * 12.0 * Math.Exp(-(p.X * p.X + p.Z * p.Z) / 12.0);
        v += new Vec3(0, 0, stallLift);

        return v;
    }

    private static Vec3 RankinePair(Vec3 p, double strength, double separation)
    {
        // Source upstream, sink downstream along X for a "body" blockage
        var s = new Vec3(-separation * 0.5, 0, 0.25);
        var t = new Vec3(separation * 0.5, 0, 0.25);
        return Source(p, s, strength) + Source(p, t, -strength);
    }

    private static Vec3 Source(Vec3 p, Vec3 origin, double m)
    {
        Vec3 r = p - origin;
        double dist = Math.Max(r.Length, 0.08);
        double factor = m / (4 * Math.PI * dist * dist * dist);
        return r * factor;
    }

    private Vec3 GroundMirror(Vec3 p, double strength)
    {
        var mirror = new Vec3(p.X, p.Y, -p.Z);
        bool below = p.Z < 0.05;
        Vec3 ground = Source(p, new Vec3(-1.5, 0, 0.05), strength);
        if (below)
        {
            ground *= 1.5;
        }

        Vec3 mirrorVel = Source(mirror, new Vec3(-1.5, 0, 0.05), strength);
        return ground + mirrorVel * (p.Z < 0 ? -1 : 1);
    }
}
