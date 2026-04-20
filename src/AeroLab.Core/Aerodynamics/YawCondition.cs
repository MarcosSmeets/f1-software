using AeroLab.Core.Units;

namespace AeroLab.Core.Aerodynamics;

public readonly record struct YawCondition(Degrees Sideslip)
{
    public static YawCondition Straight => new(Degrees.Zero);

    public override string ToString() => $"β={Sideslip.Value:+0.##;-0.##}°";
}
