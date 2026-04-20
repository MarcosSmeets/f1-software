using System.Numerics;
using AeroLab.Analysis.FlowSynth;
using SharpGLTF.Schema2;

namespace AeroLab.App.Flow;

/// <summary>Loads a GLB mesh, extracts unique triangle edges, and normalizes pose/scale for Flow projection (+X forward, ±Y width, +Z up).</summary>
public static class GltfCarGeometry
{
    public const string DefaultCarAssetUri = "avares://AeroLab.App/Assets/Models/f1_style_car.glb";

    /// <summary>Loads GLB from a stream (caller owns disposal). Units assumed metres (glTF default).</summary>
    public static bool TryLoadEdges(Stream glbStream, out IReadOnlyList<(Vec3 A, Vec3 B)> edges)
    {
        edges = Array.Empty<(Vec3, Vec3)>();
        try
        {
            glbStream.Position = 0;
            ModelRoot model = ModelRoot.ReadGLB(glbStream);
            List<(Vec3, Vec3)> raw = CollectEdges(model);
            if (raw.Count == 0)
            {
                return false;
            }

            edges = NormalizeEdges(raw, targetLengthMeters: 5.5);
            return edges.Count > 0;
        }
        catch
        {
            return false;
        }
    }

    private static List<(Vec3, Vec3)> CollectEdges(ModelRoot model)
    {
        var segmentKeys = new HashSet<(long Ax, long Ay, long Az, long Bx, long By, long Bz)>();
        var edges = new List<(Vec3, Vec3)>();

        Scene scene = model.LogicalScenes.Count > 0 ? model.LogicalScenes[0] : throw new InvalidOperationException("GLB has no scenes.");

        foreach (Node root in scene.VisualChildren)
        {
            Visit(root, Matrix4x4.Identity);
        }

        void Visit(Node node, Matrix4x4 parentWorld)
        {
            Matrix4x4 world = parentWorld * node.LocalMatrix;
            if (node.Mesh is not null)
            {
                foreach (MeshPrimitive primitive in node.Mesh.Primitives)
                {
                    Accessor? posAccessor = primitive.GetVertexAccessor("POSITION");
                    if (posAccessor is null)
                    {
                        continue;
                    }

                    IList<Vector3> positions = posAccessor.AsVector3Array();
                    foreach ((int i0, int i1, int i2) in primitive.GetTriangleIndices())
                    {
                        AddEdge(Vector3.Transform(positions[i0], world), Vector3.Transform(positions[i1], world));
                        AddEdge(Vector3.Transform(positions[i1], world), Vector3.Transform(positions[i2], world));
                        AddEdge(Vector3.Transform(positions[i2], world), Vector3.Transform(positions[i0], world));
                    }
                }
            }

            foreach (Node child in node.VisualChildren)
            {
                Visit(child, world);
            }
        }

        void AddEdge(Vector3 a, Vector3 b)
        {
            Vec3 va = ToVec3(a);
            Vec3 vb = ToVec3(b);
            if ((va - vb).LengthSquared < 1e-18)
            {
                return;
            }

            long Q(double v) => (long)Math.Round(v * 10000.0, MidpointRounding.AwayFromZero);
            Vec3 lo = va;
            Vec3 hi = vb;
            if (LexGreater(va, vb))
            {
                (lo, hi) = (vb, va);
            }

            var key = (Q(lo.X), Q(lo.Y), Q(lo.Z), Q(hi.X), Q(hi.Y), Q(hi.Z));
            if (segmentKeys.Add(key))
            {
                edges.Add((lo, hi));
            }
        }

        return edges;
    }

    private static IReadOnlyList<(Vec3 A, Vec3 B)> NormalizeEdges(IReadOnlyList<(Vec3 A, Vec3 B)> edges, double targetLengthMeters)
    {
        if (edges.Count == 0)
        {
            return Array.Empty<(Vec3, Vec3)>();
        }

        Vec3 min = edges[0].A;
        Vec3 max = edges[0].A;
        foreach ((Vec3 a, Vec3 b) in edges)
        {
            min = Min(min, a);
            min = Min(min, b);
            max = Max(max, a);
            max = Max(max, b);
        }

        Vec3 center = (min + max) * 0.5;

        Vec3 ShiftMin = min - center;
        Vec3 ShiftMax = max - center;
        double ex = ShiftMax.X - ShiftMin.X;
        double ey = ShiftMax.Y - ShiftMin.Y;
        double ez = ShiftMax.Z - ShiftMin.Z;
        double[] extents = [ex, ey, ez];
        int[] axes = [0, 1, 2];
        Array.Sort(extents, axes, Comparer<double>.Create((x, y) => y.CompareTo(x)));

        int axisLength = axes[0];
        int axisWidth = axes[1];
        int axisHeight = axes[2];

        Vec3 Permute(Vec3 v)
        {
            double[] c = [v.X, v.Y, v.Z];
            return new Vec3(c[axisLength], c[axisWidth], c[axisHeight]);
        }

        min = Permute(min - center);
        max = Permute(max - center);

        double lengthX = max.X - min.X;
        if (lengthX < 1e-9)
        {
            return Array.Empty<(Vec3, Vec3)>();
        }

        double scale = targetLengthMeters / lengthX;

        var result = new List<(Vec3, Vec3)>(edges.Count);
        foreach ((Vec3 a, Vec3 b) in edges)
        {
            Vec3 ta = Permute(a - center) * scale;
            Vec3 tb = Permute(b - center) * scale;
            result.Add((ta, tb));
        }

        return result;
    }

    private static Vec3 ToVec3(Vector3 v) => new(v.X, v.Y, v.Z);

    private static bool LexGreater(Vec3 a, Vec3 b)
    {
        if (a.X != b.X)
        {
            return a.X > b.X;
        }

        if (a.Y != b.Y)
        {
            return a.Y > b.Y;
        }

        return a.Z > b.Z;
    }

    private static Vec3 Min(Vec3 a, Vec3 b) => new(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Min(a.Z, b.Z));

    private static Vec3 Max(Vec3 a, Vec3 b) => new(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y), Math.Max(a.Z, b.Z));
}
