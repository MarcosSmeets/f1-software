using AeroLab.Analysis.Correlation;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using AeroLab.Data.Synthetic;

namespace AeroLab.Tests.Analysis;

public class CorrelationEngineTests
{
    [Fact]
    public void Correlate_TunnelVsCfd_HasHighRSquared_OnSharedGrid()
    {
        var plan = new SweepPlan(
            FrontMin: new(15), FrontMax: new(35), FrontSteps: 9,
            RearMin: new(35), RearMax: new(75), RearSteps: 9,
            YawMin: new(0), YawMax: new(6), YawSteps: 3,
            TestSpeed: new(50), ScaleFactor: 0.6);

        var gen = new SyntheticRunGenerator();
        Run tunnel = gen.Generate(plan, RunSource.Tunnel, seed: 123);
        Run cfd = gen.Generate(plan, RunSource.Cfd, seed: 123);

        var engine = new CorrelationEngine();
        var report = engine.Correlate(tunnel, cfd);

        report.Pairs.Count.Should().Be(tunnel.Points.Count);
        report.CL.RSquared.Should().BeGreaterThan(0.95);
    }
}
