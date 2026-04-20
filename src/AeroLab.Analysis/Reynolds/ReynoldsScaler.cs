namespace AeroLab.Analysis.Reynolds;

/// <summary>
/// Scale tunnel / CFD coefficients between Reynolds numbers (turbulent CD ~ Re^-0.2; CL treated as invariant at first order).
/// </summary>
public static class ReynoldsScaler
{
    /// <summary>Exponent for CD Reynolds scaling (boundary-layer driven drag).</summary>
    public const double CdReynoldsExponent = -0.2;

    public static double ScaleCd(double cdAtReferenceRe, double referenceRe, double targetRe)
    {
        if (referenceRe <= 0 || targetRe <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(referenceRe), "Reynolds numbers must be positive.");
        }

        double ratio = Math.Pow(targetRe / referenceRe, CdReynoldsExponent);
        return cdAtReferenceRe * ratio;
    }

    /// <summary>Lift coefficient assumed invariant under modest Re changes for portfolio correlation.</summary>
    public static double ScaleCl(double clAtReferenceRe, double referenceRe, double targetRe)
        => clAtReferenceRe;
}
