using AeroLab.Core.Abstractions;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using Parquet.Serialization;

namespace AeroLab.Data.Persistence;

public sealed class ParquetRunRepository : IRunRepository
{
    private readonly string _root;

    public ParquetRunRepository(string rootDirectory)
    {
        _root = rootDirectory;
        Directory.CreateDirectory(_root);
    }

    public async Task SaveAsync(Run run, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var rows = run.Points.Select(p => new RunParquetRecord
        {
            RunId = run.Id.ToString("D"),
            Timestamp = run.Timestamp.ToString("O"),
            Source = run.Source.ToString(),
            ConfigurationId = run.ConfigurationId,
            ScaleFactor = run.ScaleFactor,
            TestSpeedMs = run.TestSpeed.Value,
            Reynolds = run.Reynolds,
            FrontMm = p.Height.Front.Value,
            RearMm = p.Height.Rear.Value,
            YawDeg = p.Yaw.Sideslip.Value,
            CL = p.Coeff.CL,
            CD = p.Coeff.CD,
            CoPx = p.Coeff.CoPx,
            CoPz = p.Coeff.CoPz,
            SigmaCL = p.Sigma?.CL,
            SigmaCD = p.Sigma?.CD,
            SigmaCoPx = p.Sigma?.CoPx,
        }).ToList();

        string path = Path.Combine(_root, $"{run.Id:D}.parquet");
        await using var fs = File.Create(path);
        await ParquetSerializer.SerializeAsync(rows, fs, cancellationToken: cancellationToken);
    }

    public async Task<Run?> LoadAsync(Guid runId, CancellationToken cancellationToken = default)
    {
        string path = Path.Combine(_root, $"{runId:D}.parquet");
        if (!File.Exists(path))
        {
            return null;
        }

        await using var fs = File.OpenRead(path);
        IList<RunParquetRecord> rows =
            await ParquetSerializer.DeserializeAsync<RunParquetRecord>(fs, cancellationToken: cancellationToken);
        if (rows.Count == 0)
        {
            return null;
        }

        RunParquetRecord head = rows[0];
        var metaId = Guid.Parse(head.RunId);
        var timestamp = DateTimeOffset.Parse(head.Timestamp, System.Globalization.CultureInfo.InvariantCulture);
        var source = Enum.Parse<RunSource>(head.Source);

        var points = rows.Select(r => new AeroPoint(
            new RideHeight(new Millimetres(r.FrontMm), new Millimetres(r.RearMm)),
            new YawCondition(new Degrees(r.YawDeg)),
            new Coefficient(r.CL, r.CD, r.CoPx, r.CoPz),
            r.SigmaCL.HasValue || r.SigmaCD.HasValue || r.SigmaCoPx.HasValue
                ? new Coefficient(r.SigmaCL ?? 0, r.SigmaCD ?? 0, r.SigmaCoPx ?? 0)
                : null)).ToList();

        return new Run(
            metaId,
            source,
            timestamp,
            head.ConfigurationId,
            head.ScaleFactor,
            new MetresPerSecond(head.TestSpeedMs),
            head.Reynolds,
            points,
            new Dictionary<string, string> { ["loaded_from"] = "parquet" });
    }

    public Task<IReadOnlyList<Guid>> ListRunIdsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var ids = new List<Guid>();
        foreach (string path in Directory.EnumerateFiles(_root, "*.parquet"))
        {
            if (Guid.TryParse(Path.GetFileNameWithoutExtension(path), out Guid id))
            {
                ids.Add(id);
            }
        }

        return Task.FromResult<IReadOnlyList<Guid>>(ids);
    }
}
