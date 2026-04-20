using AeroLab.Core.Aerodynamics;
using AeroLab.Data.Import;
using AeroLab.Data.Persistence;
using AeroLab.Data.Synthetic;

namespace AeroLab.Tests.Data;

public class CsvRunImporterTests
{
    [Fact]
    public async Task RoundTrip_WithCsvExporter()
    {
        var plan = new SweepPlan(
            FrontMin: new(18), FrontMax: new(22), FrontSteps: 3,
            RearMin: new(45), RearMax: new(50), RearSteps: 3,
            YawMin: new(0), YawMax: new(0), YawSteps: 1,
            TestSpeed: new(50), ScaleFactor: 0.6);

        var gen = new SyntheticRunGenerator();
        Run original = gen.Generate(plan, RunSource.Tunnel, seed: 5);

        string path = Path.Combine(Path.GetTempPath(), "aero_roundtrip_" + Guid.NewGuid().ToString("N") + ".csv");
        try
        {
            var exporter = new CsvExporter();
            await exporter.ExportRunAsync(original, path);

            using var reader = new StreamReader(path);
            Run loaded = CsvRunImporter.ImportTunnelRun(reader);

            loaded.Points.Count.Should().Be(original.Points.Count);
            loaded.Points[0].Coeff.CL.Should().BeApproximately(original.Points[0].Coeff.CL, 1e-9);
        }
        finally
        {
            try
            { File.Delete(path); }
            catch { /* ignore */ }
        }
    }
}
