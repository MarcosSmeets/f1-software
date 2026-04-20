using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using AeroLab.Data.Persistence;
using AeroLab.Data.Sessions;
using AeroLab.Data.Synthetic;

namespace AeroLab.Tests.Data;

public class ParquetPersistenceTests
{
    [Fact]
    public async Task ParquetRunRepository_RoundTrips()
    {
        string dir = Path.Combine(Path.GetTempPath(), "aerolab_parquet_" + Guid.NewGuid().ToString("N"));
        var repo = new ParquetRunRepository(dir);
        var plan = new SweepPlan(
            FrontMin: new(15), FrontMax: new(25), FrontSteps: 3,
            RearMin: new(40), RearMax: new(50), RearSteps: 3,
            YawMin: new(0), YawMax: new(0), YawSteps: 1,
            TestSpeed: new(50), ScaleFactor: 0.6);
        var gen = new SyntheticRunGenerator();
        Run original = gen.Generate(plan, RunSource.Tunnel, 99);
        await repo.SaveAsync(original);
        Run? loaded = await repo.LoadAsync(original.Id);
        loaded.Should().NotBeNull();
        loaded!.Id.Should().Be(original.Id);
        loaded.Points.Count.Should().Be(original.Points.Count);
        loaded.Points[0].Coeff.CL.Should().BeApproximately(original.Points[0].Coeff.CL, 1e-9);
        try
        { Directory.Delete(dir, true); }
        catch { /* ignore */ }
    }

    [Fact]
    public void SessionStore_CreatesManifest()
    {
        string baseDir = Path.Combine(Path.GetTempPath(), "aerolab_sess_" + Guid.NewGuid().ToString("N"));
        var store = new SessionStore(baseDir);
        var m = store.CreateSession("test-session");
        m.Id.Should().NotBeEmpty();
        var loaded = store.LoadManifest(m.Id);
        loaded.Should().NotBeNull();
        loaded!.Name.Should().Be("test-session");
        Directory.Exists(store.GetRunsDirectory(m.Id)).Should().BeTrue();
        try
        { Directory.Delete(baseDir, true); }
        catch { /* ignore */ }
    }
}
