namespace AeroLab.Core.Units;

public readonly record struct Degrees(double Value) : IComparable<Degrees>
{
    public static Degrees Zero => new(0);

    public double Radians => Value * Math.PI / 180.0;

    public static Degrees operator +(Degrees a, Degrees b) => new(a.Value + b.Value);
    public static Degrees operator -(Degrees a, Degrees b) => new(a.Value - b.Value);
    public static Degrees operator -(Degrees a) => new(-a.Value);

    public int CompareTo(Degrees other) => Value.CompareTo(other.Value);

    public override string ToString() => $"{Value:0.##}°";
}
