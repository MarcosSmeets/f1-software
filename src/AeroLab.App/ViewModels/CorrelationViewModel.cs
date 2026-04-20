using System.Threading.Tasks;
using AeroLab.Core.Abstractions;
using AeroLab.Core.Aerodynamics;
using AeroLab.Data.Synthetic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScottPlot;
using ScottPlot.Avalonia;

namespace AeroLab.App.ViewModels;

public partial class CorrelationViewModel : ViewModelBase
{
    private readonly SyntheticRunGenerator _generator;
    private readonly IAeroMapBuilder _mapBuilder;
    private readonly ICorrelationEngine _correlation;

    private AvaPlot? _scatterCl;
    private AvaPlot? _heatmapDiv;
    private AeroMap? _lastTunnelMap;
    private AeroMap? _lastCfdMap;

    [ObservableProperty]
    private string _statusText =
        "Gera runs de túnel e CFD com o mesmo plano e seed, depois correlaciona.";

    [ObservableProperty] private int _seed = 42;
    [ObservableProperty] private int _yawSliceIndex;
    [ObservableProperty] private double _rSquaredCl;
    [ObservableProperty] private double _rmseCl;
    [ObservableProperty] private double _biasCl;
    [ObservableProperty] private bool _isBusy;

    public CorrelationViewModel(
        SyntheticRunGenerator generator,
        IAeroMapBuilder mapBuilder,
        ICorrelationEngine correlation)
    {
        _generator = generator;
        _mapBuilder = mapBuilder;
        _correlation = correlation;
    }

    public void AttachPlots(AvaPlot scatterCl, AvaPlot heatmapDiv)
    {
        _scatterCl = scatterCl;
        _heatmapDiv = heatmapDiv;
        scatterCl.Plot.Title("CFD vs Tunnel (CL)");
        scatterCl.Plot.XLabel("Tunnel CL");
        scatterCl.Plot.YLabel("CFD CL");
        heatmapDiv.Plot.Title("ΔCL (tunnel − CFD) • heatmap");
        heatmapDiv.Plot.XLabel("Front ride height [mm]");
        heatmapDiv.Plot.YLabel("Rear ride height [mm]");
        scatterCl.Refresh();
        heatmapDiv.Refresh();
    }

    partial void OnYawSliceIndexChanged(int value)
    {
        if (_lastTunnelMap is not null && _lastCfdMap is not null)
            RenderDivergence(_lastTunnelMap, _lastCfdMap);
    }

    [RelayCommand]
    private async Task GenerateAsync()
    {
        if (_scatterCl is null || _heatmapDiv is null)
        {
            return;
        }

        IsBusy = true;
        StatusText = "Gerando túnel + CFD…";
        try
        {
            var plan = new SweepPlan(
                FrontMin: new(15), FrontMax: new(35), FrontSteps: 11,
                RearMin: new(35), RearMax: new(75), RearSteps: 11,
                YawMin: new(0), YawMax: new(6), YawSteps: 3,
                TestSpeed: new(50), ScaleFactor: 0.6);

            Run tunnel = await Task.Run(() => _generator.Generate(plan, RunSource.Tunnel, Seed));
            Run cfd = await Task.Run(() => _generator.Generate(plan, RunSource.Cfd, Seed));

            var report = await Task.Run(() => _correlation.Correlate(tunnel, cfd));

            RSquaredCl = report.CL.RSquared;
            RmseCl = report.CL.Rmse;
            BiasCl = report.CL.MeanBias;

            RenderScatter(report.Pairs.Select(p => p.Tunnel.Coeff.CL).ToArray(),
                report.Pairs.Select(p => p.Cfd.Coeff.CL).ToArray());

            AeroMap mapT = await Task.Run(() => _mapBuilder.Build(tunnel, 81, 81));
            AeroMap mapC = await Task.Run(() => _mapBuilder.Build(cfd, 81, 81));
            _lastTunnelMap = mapT;
            _lastCfdMap = mapC;
            RenderDivergence(mapT, mapC);

            StatusText =
                $"{report.Pairs.Count} pares • R²(CL)={report.CL.RSquared:0.###} • RMSE={report.CL.Rmse:0.###} • Δ médio(CL) bias={report.CL.MeanBias:0.###}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void RenderScatter(double[] tunnelCl, double[] cfdCl)
    {
        if (_scatterCl is null)
        {
            return;
        }

        var plot = _scatterCl.Plot;
        plot.Clear();
        if (tunnelCl.Length == 0)
        { _scatterCl.Refresh(); return; }
        var sig = plot.Add.Scatter(tunnelCl, cfdCl);
        sig.LineWidth = 0;
        sig.MarkerSize = 7;
        sig.Color = new ScottPlot.Color(255, 176, 0);

        double min = Math.Min(tunnelCl.Min(), cfdCl.Min());
        double max = Math.Max(tunnelCl.Max(), cfdCl.Max());
        plot.Add.Line(min, min, max, max);
        plot.Axes.AutoScale();
        _scatterCl.Refresh();
    }

    private void RenderDivergence(AeroMap tunnel, AeroMap cfd)
    {
        if (_heatmapDiv is null)
        {
            return;
        }

        int k = Math.Clamp(YawSliceIndex, 0, tunnel.YawAxis.Length - 1);
        int nf = tunnel.FrontHeightAxis.Length;
        int nr = tunnel.RearHeightAxis.Length;
        var delta = new double[nf, nr];
        for (int i = 0; i < nf; i++)
        {
            for (int j = 0; j < nr; j++)
            {
                delta[j, i] = tunnel.CL[i, j, k] - cfd.CL[i, j, k];
            }
        }

        var plot = _heatmapDiv.Plot;
        plot.Clear();
        var hm = plot.Add.Heatmap(delta);
        hm.Extent = new CoordinateRect(
            tunnel.FrontHeightAxis[0], tunnel.FrontHeightAxis[^1],
            tunnel.RearHeightAxis[0], tunnel.RearHeightAxis[^1]);
        hm.Colormap = new ScottPlot.Colormaps.Turbo();
        plot.Add.ColorBar(hm);
        plot.Title($"ΔCL tunnel−CFD • β={tunnel.YawAxis[k]:0.0}°");
        plot.Axes.AutoScale();
        _heatmapDiv.Refresh();
    }
}
