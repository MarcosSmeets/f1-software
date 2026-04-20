using AeroLab.Core.Aerodynamics;

namespace AeroLab.Core.Correlation;

public sealed record RegressionStats(
    double RSquared,
    double Rmse,
    double Mae,
    double MeanBias,
    double Slope,
    double Intercept);

public sealed record PairedSample(AeroPoint Tunnel, AeroPoint Cfd);

public sealed record CorrelationReport(
    IReadOnlyList<PairedSample> Pairs,
    RegressionStats CL,
    RegressionStats CD,
    int TunnelOnlyCount,
    int CfdOnlyCount);
