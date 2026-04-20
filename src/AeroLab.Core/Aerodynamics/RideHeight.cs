using AeroLab.Core.Units;

namespace AeroLab.Core.Aerodynamics;

public readonly record struct RideHeight(Millimetres Front, Millimetres Rear)
{
    public double Rake => Rear.Value - Front.Value;

    public override string ToString() => $"FH={Front.Value:0.#}mm RH={Rear.Value:0.#}mm";
}
