using AeroLab.Analysis.Parts;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using AeroLab.Data.Synthetic;

namespace AeroLab.Tests.Analysis;

public class PartsDeltaBucketsTests
{
    [Fact]
    public void ByYawRounded_GroupsBySideslip()
    {
        var plan = new SweepPlan(
            FrontMin: new(15), FrontMax: new(25), FrontSteps: 3,
            RearMin: new(40), RearMax: new(50), RearSteps: 3,
            YawMin: new(0), YawMax: new(4), YawSteps: 2,
            TestSpeed: new(50), ScaleFactor: 0.6);

        var gen = new SyntheticRunGenerator();
        Run b = gen.Generate(plan, RunSource.Tunnel, seed: 22, clScale: 1.0);
        Run c = gen.Generate(plan, RunSource.Tunnel, seed: 22, clScale: 1.02);

        var buckets = PartsDeltaBuckets.ByYawRounded(b, c);
        buckets.Count.Should().BeGreaterThan(0);
        buckets.Sum(x => x.Count).Should().Be(b.Points.Count);
    }
}
