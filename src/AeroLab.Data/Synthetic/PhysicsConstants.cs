namespace AeroLab.Data.Synthetic;

internal static class PhysicsConstants
{
    public const double FrontHeightRef = 25.0;
    public const double RearHeightRef = 55.0;
    public const double FrontWeight = 0.65;

    public const double ClMax = 3.6;
    public const double K1 = 1.8;
    public const double ClStall = 0.9;
    public const double HStall = 0.55;
    public const double StallWidth = 0.05;

    public const double Cd0 = 0.85;
    public const double KInduced = 0.045;
    public const double Kh = 0.02;

    public const double YawClCoeff = 0.0008;
    public const double YawCdCoeff = 0.004;
    public const double YawCopCoeff = 0.0035;

    public const double CopxBase = 0.42;
    public const double CopxPitchGain = 0.10;

    public const double AirDensity = 1.225;
    public const double KinematicViscosity = 1.516e-5;
}
