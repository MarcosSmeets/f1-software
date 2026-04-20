using AeroLab.Core.Units;

namespace AeroLab.Core.Aerodynamics;

public sealed record Run(
    Guid Id,
    RunSource Source,
    DateTimeOffset Timestamp,
    string ConfigurationId,
    double ScaleFactor,
    MetresPerSecond TestSpeed,
    double Reynolds,
    IReadOnlyList<AeroPoint> Points,
    IReadOnlyDictionary<string, string> Metadata)
{
    public int PointCount => Points.Count;
}
