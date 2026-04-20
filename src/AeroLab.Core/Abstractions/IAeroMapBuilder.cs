using AeroLab.Core.Aerodynamics;

namespace AeroLab.Core.Abstractions;

/// <summary>
/// Builds a regular ride-height × yaw grid (<see cref="AeroMap"/>) from scattered
/// tunnel/CFD run points by interpolating CL/CD with bicubic tensor splines.
/// </summary>
public interface IAeroMapBuilder
{
    /// <summary>Interpolates the given <paramref name="run"/> onto a regular grid.</summary>
    /// <param name="run">Run with scattered points covering the ride-height/yaw envelope.</param>
    /// <param name="frontResolution">Number of samples along the front ride-height axis.</param>
    /// <param name="rearResolution">Number of samples along the rear ride-height axis.</param>
    AeroMap Build(Run run, int frontResolution = 41, int rearResolution = 41);
}
