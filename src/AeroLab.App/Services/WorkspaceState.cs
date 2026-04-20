using AeroLab.Core.Aerodynamics;

namespace AeroLab.App.Services;

/// <summary>Cross-module workspace: last Aero Map tunnel run drives Flow defaults and export metadata.</summary>
public sealed class WorkspaceState
{
    public Run? LastTunnelRun { get; private set; }
    public SweepPlan? LastSweepPlan { get; private set; }
    public double LastPeakCl { get; private set; }
    public int LastSeed { get; private set; }

    public event EventHandler? Changed;

    public void SetFromAeroMap(Run run, SweepPlan plan, double peakCl, int seed)
    {
        LastTunnelRun = run;
        LastSweepPlan = plan;
        LastPeakCl = peakCl;
        LastSeed = seed;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Suggested wind-tunnel visualization β (deg) and stall blend from last map peak CL.</summary>
    public (double yawDeg, double stallBlend) GetSuggestedFlowParameters()
    {
        double stallDefault = Math.Clamp(1.15 - LastPeakCl / 4.2, 0.05, 0.92);
        if (LastSweepPlan is null)
        {
            return (3.0, stallDefault);
        }

        double yawMid = LastSweepPlan.YawSteps <= 1
            ? LastSweepPlan.YawMin.Value
            : (LastSweepPlan.YawMin.Value + LastSweepPlan.YawMax.Value) / 2.0;

        return (yawMid, stallDefault);
    }

    public string SummaryLine =>
        LastTunnelRun is null
            ? "Sem run de túnel recente."
            : $"{LastTunnelRun.PointCount} pts • seed {LastSeed} • peak CL {LastPeakCl:0.###}";

    /// <summary>Sets workspace from an imported CSV run (SweepPlan unknown).</summary>
    public void SetImportedTunnelRun(Run run)
    {
        LastTunnelRun = run;
        LastSweepPlan = null;
        LastPeakCl = run.Points.Count == 0 ? 0 : run.Points.Max(p => p.Coeff.CL);
        LastSeed = 0;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
