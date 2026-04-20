using AeroLab.Core.Aerodynamics;

namespace AeroLab.Core.Abstractions;

public interface IAeroMapBuilder
{
    AeroMap Build(Run run, int frontResolution = 41, int rearResolution = 41);
}
