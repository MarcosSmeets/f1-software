using AeroLab.Core.Aerodynamics;

namespace AeroLab.Data.Synthetic;

public static class PorpoisingCurve
{
    public static Coefficient Evaluate(double frontHeightMm, double rearHeightMm, double yawDeg)
    {
        double hf = frontHeightMm / PhysicsConstants.FrontHeightRef;
        double hr = rearHeightMm / PhysicsConstants.RearHeightRef;
        double hEff = PhysicsConstants.FrontWeight * hf + (1 - PhysicsConstants.FrontWeight) * hr;
        hEff = Math.Max(hEff, 0.05);

        double clClean = PhysicsConstants.ClMax * (1 - Math.Exp(-PhysicsConstants.K1 / hEff))
                         - PhysicsConstants.ClStall * Sigmoid((PhysicsConstants.HStall - hEff) / PhysicsConstants.StallWidth);

        double cdClean = PhysicsConstants.Cd0 + PhysicsConstants.KInduced * clClean * clClean
                         + PhysicsConstants.Kh * Math.Max(1 / hEff - 1, 0);

        double copClean = PhysicsConstants.CopxBase + PhysicsConstants.CopxPitchGain * (hr - hf) / hEff;

        double cl = clClean * (1 - PhysicsConstants.YawClCoeff * yawDeg * yawDeg);
        double cd = cdClean + PhysicsConstants.YawCdCoeff * Math.Abs(yawDeg);
        double cop = copClean + PhysicsConstants.YawCopCoeff * yawDeg / 6.0;

        return new Coefficient(cl, cd, cop);
    }

    private static double Sigmoid(double x) => 1.0 / (1.0 + Math.Exp(-x));
}
