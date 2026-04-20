using AeroLab.Analysis.FlowSynth;

namespace AeroLab.App.Flow;

/// <summary>Open-wheel silhouette edges (portfolio placeholder; replace with licensed glTF mesh later).</summary>
public static class CarWireframe
{
    public static IReadOnlyList<(Vec3 A, Vec3 B)> EdgesMm()
    {
        double L = 5.5;
        double W = 2.0;
        double H = 0.95;

        Vec3 fr = new(L * 0.45, -W / 2, H * 0.35);
        Vec3 fl = new(L * 0.45, W / 2, H * 0.35);
        Vec3 rr = new(-L * 0.45, -W / 2, H * 0.35);
        Vec3 rl = new(-L * 0.45, W / 2, H * 0.35);

        Vec3 frLow = fr with { Z = 0.05 };
        Vec3 flLow = fl with { Z = 0.05 };
        Vec3 rrLow = rr with { Z = 0.05 };
        Vec3 rlLow = rl with { Z = 0.05 };

        var edges = new List<(Vec3, Vec3)>
        {
            (frLow, flLow), (flLow, rlLow), (rlLow, rrLow), (rrLow, frLow),
            (fr, fl), (fl, rl), (rl, rr), (rr, fr),
            (frLow, fr), (flLow, fl), (rlLow, rl), (rrLow, rr),
            (new Vec3(L * 0.15, 0, H * 0.65), new Vec3(-L * 0.35, 0, H * 0.55)),
            (new Vec3(L * 0.15, -W * 0.35, H * 0.55), new Vec3(L * 0.15, W * 0.35, H * 0.55)),
        };

        return edges;
    }
}
