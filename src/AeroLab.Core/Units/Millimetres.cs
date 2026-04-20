namespace AeroLab.Core.Units;

public readonly record struct Millimetres(double Value) : IComparable<Millimetres>
{
    public static Millimetres Zero => new(0);

    public static Millimetres operator +(Millimetres a, Millimetres b) => new(a.Value + b.Value);
    public static Millimetres operator -(Millimetres a, Millimetres b) => new(a.Value - b.Value);
    public static Millimetres operator *(Millimetres a, double scalar) => new(a.Value * scalar);
    public static Millimetres operator /(Millimetres a, double scalar) => new(a.Value / scalar);

    public int CompareTo(Millimetres other) => Value.CompareTo(other.Value);

    public override string ToString() => $"{Value:0.##} mm";
}
