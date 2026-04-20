using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Correlation;

namespace AeroLab.Core.Abstractions;

public sealed record CorrelationOptions(
    double HeightToleranceMm = 0.51,
    double YawToleranceDeg = 0.51);

public interface ICorrelationEngine
{
    CorrelationReport Correlate(Run tunnel, Run cfd, CorrelationOptions? options = null);
}
