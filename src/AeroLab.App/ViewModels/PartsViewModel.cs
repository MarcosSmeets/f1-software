using System.Threading.Tasks;
using AeroLab.Analysis.Parts;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using AeroLab.Data.Synthetic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AeroLab.App.ViewModels;

public partial class PartsViewModel : ViewModelBase
{
    private readonly SyntheticRunGenerator _generator;
    private readonly PartEvaluator _evaluator;

    [ObservableProperty] private int _seed = 101;
    [ObservableProperty] private double _meanDeltaCl;
    [ObservableProperty] private double _pValue;
    [ObservableProperty] private double _tValue;
    [ObservableProperty] private string _statusText =
        "Compara baseline vs config com +5% CL (mesmo plano de varrimento).";

    public PartsViewModel(SyntheticRunGenerator generator, PartEvaluator evaluator)
    {
        _generator = generator;
        _evaluator = evaluator;
    }

    [RelayCommand]
    private Task EvaluateAsync()
    {
        var plan = new SweepPlan(
            FrontMin: new(15), FrontMax: new(35), FrontSteps: 7,
            RearMin: new(35), RearMax: new(75), RearSteps: 7,
            YawMin: new(0), YawMax: new(4), YawSteps: 2,
            TestSpeed: new(50), ScaleFactor: 0.6);

        Run baseline = _generator.Generate(plan, RunSource.Tunnel, Seed, "baseline", clScale: 1.0);
        Run candidate = _generator.Generate(plan, RunSource.Tunnel, Seed, "high_cl", clScale: 1.05);

        PartEvaluationResult r = _evaluator.Evaluate(baseline, candidate);
        MeanDeltaCl = r.MeanDeltaCl;
        PValue = r.PValueTwoSided;
        TValue = r.TValue;
        StatusText =
            $"ΔCL̄={r.MeanDeltaCl:0.####} • t={r.TValue:0.##} • p={r.PValueTwoSided:0.###} • N={r.PairedSamples}";
        return Task.CompletedTask;
    }
}
