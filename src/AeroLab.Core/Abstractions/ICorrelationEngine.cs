using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Correlation;

namespace AeroLab.Core.Abstractions;

/// <summary>Tolerances used to pair tunnel and CFD run points during correlation.</summary>
/// <param name="HeightToleranceMm">Max ride-height distance (mm) to consider two samples paired.</param>
/// <param name="YawToleranceDeg">Max yaw difference (degrees) to consider two samples paired.</param>
public sealed record CorrelationOptions(
    double HeightToleranceMm = 0.51,
    double YawToleranceDeg = 0.51);

/// <summary>
/// Pairs tunnel and CFD runs by ride-height/yaw proximity and produces regression
/// statistics (R², RMSE) on ΔCL/ΔCD plus a per-pair divergence report.
/// </summary>
public interface ICorrelationEngine
{
    /// <summary>Correlates a tunnel run against a CFD run using the given tolerances.</summary>
    CorrelationReport Correlate(Run tunnel, Run cfd, CorrelationOptions? options = null);
}
