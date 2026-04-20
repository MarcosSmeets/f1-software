using System.Text.Json;
using System.Text.Json.Serialization;
using AeroLab.Data.Persistence;

namespace AeroLab.App.Services;

public sealed class WorkspaceExportService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Writes manifest + copies last run parquet into folder (single-run pack).</summary>
    public async Task ExportWorkspaceFolderAsync(string folderPath, WorkspaceState workspace, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        Directory.CreateDirectory(folderPath);

        var manifest = new ExportManifestDto(
            ExportedAt: DateTimeOffset.UtcNow,
            Summary: workspace.SummaryLine,
            LastSeed: workspace.LastSeed,
            LastPeakCl: workspace.LastPeakCl,
            LastRunId: workspace.LastTunnelRun?.Id,
            SweepFrontSteps: workspace.LastSweepPlan?.FrontSteps,
            SweepRearSteps: workspace.LastSweepPlan?.RearSteps,
            SweepYawSteps: workspace.LastSweepPlan?.YawSteps);

        await File.WriteAllTextAsync(
            Path.Combine(folderPath, "aerolab-export.json"),
            JsonSerializer.Serialize(manifest, JsonOptions),
            ct);

        if (workspace.LastTunnelRun is not null)
        {
            var localRepo = new ParquetRunRepository(folderPath);
            await localRepo.SaveAsync(workspace.LastTunnelRun, ct);
        }
    }

    private sealed record ExportManifestDto(
        DateTimeOffset ExportedAt,
        string Summary,
        int LastSeed,
        double LastPeakCl,
        Guid? LastRunId,
        int? SweepFrontSteps,
        int? SweepRearSteps,
        int? SweepYawSteps);
}
