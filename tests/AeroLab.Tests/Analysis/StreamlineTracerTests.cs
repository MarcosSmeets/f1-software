using AeroLab.Analysis.FlowSynth;

namespace AeroLab.Tests.Analysis;

public class StreamlineTracerTests
{
    [Fact]
    public void TraceForward_StaysInBoundingRegion()
    {
        var field = new SyntheticWindField(40, yawDegrees: 0, stallBlend: 0.2);
        var seed = new Vec3(-10, 0, 0.5);
        var line = StreamlineTracer.TraceForward(field, seed, stepSize: 0.15, maxSteps: 150);
        line.Count.Should().BeGreaterThan(5);
        foreach (Vec3 p in line)
        {
            p.Z.Should().BeGreaterThanOrEqualTo(-1);
        }
    }
}
