using System.Globalization;
using AeroLab.Core.Aerodynamics;
using CsvHelper;
using CsvHelper.Configuration;

namespace AeroLab.Data.Persistence;

public sealed class CsvExporter
{
    public async Task ExportRunAsync(Run run, string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var writer = new StreamWriter(path);
        await using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));
        csv.WriteField("run_id");
        csv.WriteField("timestamp");
        csv.WriteField("source");
        csv.WriteField("configuration_id");
        csv.WriteField("scale_factor");
        csv.WriteField("test_speed_ms");
        csv.WriteField("reynolds");
        csv.WriteField("front_mm");
        csv.WriteField("rear_mm");
        csv.WriteField("yaw_deg");
        csv.WriteField("cl");
        csv.WriteField("cd");
        csv.WriteField("copx");
        csv.WriteField("copz");
        await csv.NextRecordAsync();

        foreach (var p in run.Points)
        {
            csv.WriteField(run.Id.ToString("D"));
            csv.WriteField(run.Timestamp.ToString("O"));
            csv.WriteField(run.Source.ToString());
            csv.WriteField(run.ConfigurationId);
            csv.WriteField(run.ScaleFactor);
            csv.WriteField(run.TestSpeed.Value);
            csv.WriteField(run.Reynolds);
            csv.WriteField(p.Height.Front.Value);
            csv.WriteField(p.Height.Rear.Value);
            csv.WriteField(p.Yaw.Sideslip.Value);
            csv.WriteField(p.Coeff.CL);
            csv.WriteField(p.Coeff.CD);
            csv.WriteField(p.Coeff.CoPx);
            csv.WriteField(p.Coeff.CoPz);
            await csv.NextRecordAsync();
        }
    }
}
