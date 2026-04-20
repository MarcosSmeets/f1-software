using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using AeroLab.Data.Synthetic;

namespace AeroLab.Tests.Data;

public class SyntheticRunGeneratorTests
{
    private static SweepPlan TinyPlan() => new(
        FrontMin: new(15), FrontMax: new(35), FrontSteps: 5,
        RearMin: new(35), RearMax: new(75), RearSteps: 5,
        YawMin: new(0), YawMax: new(0), YawSteps: 1,
        TestSpeed: new(50), ScaleFactor: 0.6);

    [Fact]
    public void Generate_IsDeterministicForSameSeed()
    {
        var gen = new SyntheticRunGenerator();
        var plan = TinyPlan();

        var a = gen.Generate(plan, RunSource.Tunnel, seed: 7);
        var b = gen.Generate(plan, RunSource.Tunnel, seed: 7);

        a.Points.Count.Should().Be(b.Points.Count);
        for (int i = 0; i < a.Points.Count; i++)
        {
            a.Points[i].Coeff.CL.Should().Be(b.Points[i].Coeff.CL);
            a.Points[i].Coeff.CD.Should().Be(b.Points[i].Coeff.CD);
        }
    }

    [Fact]
    public void DifferentSeeds_ProduceDifferentRealizations()
    {
        var gen = new SyntheticRunGenerator();
        var plan = TinyPlan();

        var a = gen.Generate(plan, RunSource.Tunnel, seed: 1);
        var b = gen.Generate(plan, RunSource.Tunnel, seed: 2);

        bool anyDiff = false;
        for (int i = 0; i < a.Points.Count; i++)
        {
            if (a.Points[i].Coeff.CL != b.Points[i].Coeff.CL)
            { anyDiff = true; break; }
        }

        anyDiff.Should().BeTrue();
    }

    [Fact]
    public void PorpoisingCurve_DownforceRisesThenFalls()
    {
        double sweepMin = 8;
        double sweepMax = 40;
        int steps = 40;
        var cls = new List<double>();
        for (int i = 0; i < steps; i++)
        {
            double fh = sweepMin + (sweepMax - sweepMin) * i / (steps - 1);
            var c = PorpoisingCurve.Evaluate(fh, 55, 0);
            cls.Add(c.CL);
        }

        int peakIndex = cls.IndexOf(cls.Max());
        peakIndex.Should().BeGreaterThan(0);
        peakIndex.Should().BeLessThan(steps - 1);
        cls[0].Should().BeLessThan(cls[peakIndex]);
        cls[^1].Should().BeLessThan(cls[peakIndex]);
    }

    [Fact]
    public void TunnelNoise_IsWithinSpecOnAverage()
    {
        var rng = new Random(123);
        var spec = NoiseSpec.Tunnel();
        var injector = new NoiseInjector(rng, spec);
        var truth = new Coefficient(2.5, 1.0, 0.45);
        var samples = new List<double>();
        for (int i = 0; i < 10_000; i++)
        {
            samples.Add(injector.Apply(truth).CL - truth.CL);
        }

        double meanAbs = samples.Average(Math.Abs);
        double expectedSigma = spec.SigmaClIntercept + spec.SigmaClSlope * truth.CL;
        meanAbs.Should().BeInRange(expectedSigma * 0.5, expectedSigma * 1.5);
    }

    [Fact]
    public void CfdSource_HasDetectableSystematicBias()
    {
        var rng = new Random(456);
        var cfd = new NoiseInjector(rng, NoiseSpec.Cfd());
        double deltaSum = 0;
        int n = 1000;
        for (int i = 0; i < n; i++)
        {
            double truth = 2.0 + 1.5 * rng.NextDouble();
            double biased = cfd.Apply(new Coefficient(truth, 0.9, 0.45)).CL;
            double expected = 1.03 * truth - 0.04;
            deltaSum += Math.Abs(biased - expected);
        }
        double meanResidual = deltaSum / n;
        meanResidual.Should().BeLessThan(0.02);
    }

    [Fact]
    public void Generate_ReynoldsMatchesTestSpeed()
    {
        var gen = new SyntheticRunGenerator();
        var plan = TinyPlan();
        var run = gen.Generate(plan, RunSource.Tunnel, seed: 99);

        run.Reynolds.Should().BeGreaterThan(0);
        run.TestSpeed.Should().Be(new MetresPerSecond(50));
        run.ScaleFactor.Should().Be(0.6);
    }
}
