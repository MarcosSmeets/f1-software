using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;

namespace AeroLab.Data.Synthetic;

public sealed class SyntheticRunGenerator
{
    public Run Generate(
        SweepPlan plan,
        RunSource source,
        int seed,
        string configurationId = "baseline",
        double clScale = 1.0)
    {
        var rng = new Random(seed);
        var spec = source switch
        {
            RunSource.Tunnel => NoiseSpec.Tunnel(),
            RunSource.Cfd => NoiseSpec.Cfd(),
            _ => throw new NotSupportedException($"Source {source} not supported for synthesis."),
        };

        var noise = new NoiseInjector(rng, spec);
        var points = new List<AeroPoint>(plan.TotalPoints);

        foreach (var (front, rear, yaw) in plan.Enumerate())
        {
            var truth = PorpoisingCurve.Evaluate(front, rear, yaw);
            if (Math.Abs(clScale - 1.0) > 1e-12)
            {
                truth = new Coefficient(truth.CL * clScale, truth.CD, truth.CoPx, truth.CoPz);
            }

            var measured = noise.Apply(truth);
            var sigma = noise.SigmaEstimate(truth);

            var height = new RideHeight(new Millimetres(front), new Millimetres(rear));
            var yawCondition = new YawCondition(new Degrees(yaw));
            points.Add(new AeroPoint(height, yawCondition, measured, sigma));
        }

        double chord = 3.2 * plan.ScaleFactor;
        double reynolds = plan.TestSpeed.Value * chord / PhysicsConstants.KinematicViscosity;

        var metadata = new Dictionary<string, string>
        {
            ["generator"] = "SyntheticRunGenerator.v1",
            ["seed"] = seed.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["source"] = source.ToString(),
        };

        return new Run(
            Id: Guid.NewGuid(),
            Source: source,
            Timestamp: DateTimeOffset.UtcNow,
            ConfigurationId: configurationId,
            ScaleFactor: plan.ScaleFactor,
            TestSpeed: plan.TestSpeed,
            Reynolds: reynolds,
            Points: points,
            Metadata: metadata);
    }
}
