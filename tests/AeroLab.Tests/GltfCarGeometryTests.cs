using System.Reflection;
using AeroLab.Analysis.FlowSynth;
using AeroLab.App.Flow;

namespace AeroLab.Tests;

public sealed class GltfCarGeometryTests
{
    [Fact]
    public void TryLoadEdges_embedded_box_glb_normalizes_length_on_x()
    {
        Assembly asm = typeof(GltfCarGeometryTests).Assembly;
        string? resourceName = asm.GetManifestResourceNames()
            .SingleOrDefault(n => n.EndsWith("box.glb", StringComparison.Ordinal));
        resourceName.Should().NotBeNull();

        using Stream? stream = asm.GetManifestResourceStream(resourceName!);
        stream.Should().NotBeNull();

        bool ok = GltfCarGeometry.TryLoadEdges(stream!, out IReadOnlyList<(Vec3 A, Vec3 B)> edges);
        ok.Should().BeTrue();
        edges.Count.Should().BeGreaterThanOrEqualTo(12);

        double minX = double.PositiveInfinity;
        double maxX = double.NegativeInfinity;
        foreach ((Vec3 a, Vec3 b) in edges)
        {
            minX = Math.Min(minX, Math.Min(a.X, b.X));
            maxX = Math.Max(maxX, Math.Max(a.X, b.X));
        }

        (maxX - minX).Should().BeApproximately(5.5, 1e-2);
    }
}
