namespace AeroLab.Core.Aerodynamics;

public sealed record AeroPoint(
    RideHeight Height,
    YawCondition Yaw,
    Coefficient Coeff,
    Coefficient? Sigma = null);
