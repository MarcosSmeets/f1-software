namespace AeroLab.Core.Units;

public readonly record struct MetresPerSecond(double Value)
{
    public static MetresPerSecond Zero => new(0);

    public double KilometresPerHour => Value * 3.6;

    public override string ToString() => $"{Value:0.##} m/s";
}
