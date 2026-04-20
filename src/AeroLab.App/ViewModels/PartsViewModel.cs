using System.Threading.Tasks;
using AeroLab.Analysis.Parts;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;
using AeroLab.Data.Synthetic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScottPlot;
using ScottPlot.Avalonia;

namespace AeroLab.App.ViewModels;

public partial class PartsViewModel : ViewModelBase
{
    private readonly SyntheticRunGenerator _generator;
    private readonly PartEvaluator _evaluator;

    private AvaPlot? _clBreakPlot;
    private AvaPlot? _cdBreakPlot;

    [ObservableProperty] private int _seed = 101;
    [ObservableProperty] private double _meanDeltaCl;
    [ObservableProperty] private double _pValue;
    [ObservableProperty] private double _tValue;
    [ObservableProperty]
    private string _statusText =
        "Compara baseline vs config com +5% CL (mesmo plano de varrimento).";

    public PartsViewModel(SyntheticRunGenerator generator, PartEvaluator evaluator)
    {
        _generator = generator;
        _evaluator = evaluator;
    }

    public void AttachBreakdownPlots(AvaPlot clPlot, AvaPlot cdPlot)
    {
        _clBreakPlot = clPlot;
        _cdBreakPlot = cdPlot;
        InitialiseBreakdownPlot(clPlot.Plot, "Mean paired ΔCL by β bin");
        InitialiseBreakdownPlot(cdPlot.Plot, "Mean paired ΔCD by β bin");
        clPlot.Refresh();
        cdPlot.Refresh();
    }

    private static void InitialiseBreakdownPlot(Plot plot, string title)
    {
        plot.Title(title);
        plot.XLabel("Bin index (sorted by yaw)");
        plot.YLabel("Coefficient delta");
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

        IReadOnlyList<PartsDeltaBuckets.Bucket> buckets = PartsDeltaBuckets.ByYawRounded(baseline, candidate);
        RenderBreakdownPlots(buckets);
        return Task.CompletedTask;
    }

    private void RenderBreakdownPlots(IReadOnlyList<PartsDeltaBuckets.Bucket> buckets)
    {
        if (buckets.Count == 0)
        {
            return;
        }

        double[] xs = Enumerable.Range(0, buckets.Count).Select(i => (double)i).ToArray();
        double[] dcl = buckets.Select(b => b.MeanDeltaCl).ToArray();
        double[] dcd = buckets.Select(b => b.MeanDeltaCd).ToArray();

        if (_clBreakPlot is not null)
        {
            Plot p = _clBreakPlot.Plot;
            p.Clear();
            p.Title("Mean paired ΔCL by β bin");
            p.XLabel("Bin index");
            p.YLabel("ΔCL");
            var bp = p.Add.Bars(xs, dcl);
            bp.LegendText = "ΔCL";
            for (int i = 0; i < bp.Bars.Count && i < buckets.Count; i++)
            {
                bp.Bars[i].Label = buckets[i].Label;
            }

            p.Axes.AutoScale();
            _clBreakPlot.Refresh();
        }

        if (_cdBreakPlot is not null)
        {
            Plot p = _cdBreakPlot.Plot;
            p.Clear();
            p.Title("Mean paired ΔCD by β bin");
            p.XLabel("Bin index");
            p.YLabel("ΔCD");
            var bp = p.Add.Bars(xs, dcd);
            bp.LegendText = "ΔCD";
            for (int i = 0; i < bp.Bars.Count && i < buckets.Count; i++)
            {
                bp.Bars[i].Label = buckets[i].Label;
            }

            p.Axes.AutoScale();
            _cdBreakPlot.Refresh();
        }
    }
}
