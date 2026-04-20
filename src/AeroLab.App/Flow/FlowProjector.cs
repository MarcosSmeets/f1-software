using System.Numerics;
using AeroLab.Analysis.FlowSynth;
using Avalonia;

namespace AeroLab.App.Flow;

/// <summary>Simple side-view (X–Z) and isometric-style rotation for 2D screen drawing.</summary>
public static class FlowProjector
{
    public static Point Project(Vec3 p, double yawDeg, double pitchDeg, double scale, Vector2 center)
    {
        double yaw = yawDeg * Math.PI / 180.0;
        double pitch = pitchDeg * Math.PI / 180.0;
        double cy = Math.Cos(yaw);
        double sy = Math.Sin(yaw);
        double cp = Math.Cos(pitch);
        double sp = Math.Sin(pitch);

        double xr = p.X * cy + p.Y * sy;
        double yr = -p.X * sy + p.Y * cy;
        double zr = p.Z;

        double xs = xr;
        double zs = zr * cp + yr * sp;

        return new Point(center.X + xs * scale, center.Y - zs * scale);
    }
}
