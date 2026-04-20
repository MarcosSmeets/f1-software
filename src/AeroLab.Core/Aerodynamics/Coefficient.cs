namespace AeroLab.Core.Aerodynamics;

public readonly record struct Coefficient(double CL, double CD, double CoPx, double CoPz = 0.0)
{
    public double Efficiency => CD == 0 ? 0 : CL / CD;

    public static Coefficient operator +(Coefficient a, Coefficient b)
        => new(a.CL + b.CL, a.CD + b.CD, a.CoPx + b.CoPx, a.CoPz + b.CoPz);

    public static Coefficient operator -(Coefficient a, Coefficient b)
        => new(a.CL - b.CL, a.CD - b.CD, a.CoPx - b.CoPx, a.CoPz - b.CoPz);

    public static Coefficient operator *(Coefficient c, double scalar)
        => new(c.CL * scalar, c.CD * scalar, c.CoPx * scalar, c.CoPz * scalar);

    public override string ToString() => $"CL={CL:0.###} CD={CD:0.###} CoPx={CoPx:0.###} L/D={Efficiency:0.##}";
}
