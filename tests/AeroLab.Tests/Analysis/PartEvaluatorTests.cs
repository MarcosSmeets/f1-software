using AeroLab.Analysis.Parts;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using AeroLab.Data.Synthetic;

namespace AeroLab.Tests.Analysis;

public class PartEvaluatorTests
{
    [Fact]
    public void KnownClGain_IsHighlySignificant()
    {
        var plan = new SweepPlan(
            FrontMin: new(15), FrontMax: new(30), FrontSteps: 5,
            RearMin: new(40), RearMax: new(60), RearSteps: 5,
            YawMin: new(0), YawMax: new(0), YawSteps: 1,
            TestSpeed: new(50), ScaleFactor: 0.6);

        var gen = new SyntheticRunGenerator();
        Run baseRun = gen.Generate(plan, RunSource.Tunnel, seed: 555, clScale: 1.0);
        Run hiRun = gen.Generate(plan, RunSource.Tunnel, seed: 555, clScale: 1.05);

        var eval = new PartEvaluator();
        var r = eval.Evaluate(baseRun, hiRun);

        r.MeanDeltaCl.Should().BeGreaterThan(0);
        r.PValueTwoSided.Should().BeLessThan(0.001);
    }
}
