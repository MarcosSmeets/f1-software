using AeroLab.Core.Units;

namespace AeroLab.Core.Aerodynamics;

public sealed record SweepPlan(
    Millimetres FrontMin,
    Millimetres FrontMax,
    int FrontSteps,
    Millimetres RearMin,
    Millimetres RearMax,
    int RearSteps,
    Degrees YawMin,
    Degrees YawMax,
    int YawSteps,
    MetresPerSecond TestSpeed,
    double ScaleFactor = 0.6)
{
    public static SweepPlan DefaultTunnel() => new(
        FrontMin: new(15),
        FrontMax: new(35),
        FrontSteps: 9,
        RearMin: new(35),
        RearMax: new(75),
        RearSteps: 9,
        YawMin: new(0),
        YawMax: new(6),
        YawSteps: 3,
        TestSpeed: new(50),
        ScaleFactor: 0.6);

    public int TotalPoints => FrontSteps * RearSteps * YawSteps;

    public IEnumerable<(double front, double rear, double yaw)> Enumerate()
    {
        double df = FrontSteps <= 1 ? 0 : (FrontMax.Value - FrontMin.Value) / (FrontSteps - 1);
        double dr = RearSteps <= 1 ? 0 : (RearMax.Value - RearMin.Value) / (RearSteps - 1);
        double dy = YawSteps <= 1 ? 0 : (YawMax.Value - YawMin.Value) / (YawSteps - 1);

        for (int i = 0; i < FrontSteps; i++)
        {
            for (int j = 0; j < RearSteps; j++)
            {
                for (int k = 0; k < YawSteps; k++)
                {
                    yield return (FrontMin.Value + i * df, RearMin.Value + j * dr, YawMin.Value + k * dy);
                }
            }
        }
    }
}
