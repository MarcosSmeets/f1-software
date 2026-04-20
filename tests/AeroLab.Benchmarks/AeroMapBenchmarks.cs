using AeroLab.Analysis.AeroMaps;
using AeroLab.Core.Aerodynamics;
using AeroLab.Data.Synthetic;
using BenchmarkDotNet.Attributes;

namespace AeroLab.Benchmarks;

[MemoryDiagnoser]
public class AeroMapBenchmarks
{
    private Run _run = null!;
    private AeroMapBuilder _builder = null!;

    [Params(41, 81)]
    public int Resolution { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var generator = new SyntheticRunGenerator();
        SweepPlan plan = SweepPlan.DefaultTunnel();
        _run = generator.Generate(plan, RunSource.Tunnel, seed: 42);
        _builder = new AeroMapBuilder();
    }

    [Benchmark]
    public AeroMap BuildAeroMap() => _builder.Build(_run, Resolution, Resolution);
}
