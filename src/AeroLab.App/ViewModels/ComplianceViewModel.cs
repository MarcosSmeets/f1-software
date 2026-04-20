using System.Threading.Tasks;
using AeroLab.Compliance.Ledger;
using AeroLab.Compliance.Reporting;
using AeroLab.Compliance.Rules;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScottPlot;
using ScottPlot.Avalonia;

namespace AeroLab.App.ViewModels;

public partial class ComplianceViewModel : ViewModelBase
{
    private readonly ComplianceLedger _ledger;
    private AvaPlot? _plot;

    [ObservableProperty] private int _constructorsRank = 5;
    [ObservableProperty] private double _wttAdd = 2.0;
    [ObservableProperty] private double _cfdAdd = 4.0;
    [ObservableProperty] private string _statusText = "Defina o rank, lance horas e acompanhe o consumo ATR (ilustrativo).";
    [ObservableProperty] private double _wttUsed;
    [ObservableProperty] private double _cfdUsed;
    [ObservableProperty] private double _wttCap;
    [ObservableProperty] private double _cfdCap;
    [ObservableProperty] private string _alertText = "—";

    public ComplianceViewModel(ComplianceLedger ledger)
    {
        _ledger = ledger;
    }

    public void AttachPlot(AvaPlot plot)
    {
        _plot = plot;
        plot.Plot.Title("ATR — acumulado (WTT h e CFD MAU·h)");
        plot.Plot.XLabel("Dia do exercício");
        plot.Plot.YLabel("Horas cumulativas");
        RefreshSummary();
        RenderPlot();
        plot.Refresh();
    }

    partial void OnConstructorsRankChanged(int value)
    {
        RefreshSummary();
        RenderPlot();
    }

    private void RefreshSummary()
    {
        AllocationCaps caps = FiaSlidingScale2026.ForConstructorsRank(ConstructorsRank);
        WttCap = caps.WindTunnelHoursPerYear;
        CfdCap = caps.CfdMegaAuHoursPerYear;

        DateTimeOffset yearStart = new(DateTime.UtcNow.Year, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var window = _ledger.Since(yearStart).ToList();
        WttUsed = window.Sum(e => e.WindTunnelHours);
        CfdUsed = window.Sum(e => e.CfdMegaAuHours);

        ComplianceSummary sum = ComplianceReportBuilder.Summarize(ConstructorsRank, WttUsed, CfdUsed);
        AlertText = sum.Alert switch
        {
            ComplianceAlertLevel.Ok => "OK",
            ComplianceAlertLevel.Warning => "Aviso (>80%)",
            ComplianceAlertLevel.Critical => "Crítico (>95%)",
            ComplianceAlertLevel.OverBudget => "Orçamento excedido",
            _ => "?",
        };

        StatusText =
            $"Rank {ConstructorsRank}: WTT {WttUsed:0.#}/{WttCap:0.#} h • CFD {CfdUsed:0.#}/{CfdCap:0.#} MAUh • {AlertText}";
    }

    private void RenderPlot()
    {
        if (_plot is null)
        {
            return;
        }

        var plt = _plot.Plot;
        plt.Clear();

        DateTimeOffset yearStart = new(DateTime.UtcNow.Year, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var entries = _ledger.Since(yearStart).OrderBy(e => e.At).ToList();

        AllocationCaps caps = FiaSlidingScale2026.ForConstructorsRank(ConstructorsRank);
        double[] days;
        double[] cumWtt;
        double[] cumCfd;

        if (entries.Count == 0)
        {
            days = [0, 30];
            cumWtt = [0, 0];
            cumCfd = [0, 0];
        }
        else
        {
            double w = 0, c = 0;
            days = new double[entries.Count + 1];
            cumWtt = new double[entries.Count + 1];
            cumCfd = new double[entries.Count + 1];
            days[0] = 0;
            cumWtt[0] = cumCfd[0] = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                w += entries[i].WindTunnelHours;
                c += entries[i].CfdMegaAuHours;
                double d = (entries[i].At - yearStart).TotalDays;
                days[i + 1] = d;
                cumWtt[i + 1] = w;
                cumCfd[i + 1] = c;
            }
        }

        plt.Add.Scatter(days, cumWtt).LegendText = "WTT";
        plt.Add.Scatter(days, cumCfd).LegendText = "CFD MAUh";
        double x1 = days.Length > 0 ? days[^1] * 1.1 : 200;
        var wCap = plt.Add.Line(0, caps.WindTunnelHoursPerYear, x1, caps.WindTunnelHoursPerYear);
        wCap.LinePattern = LinePattern.Dashed;
        wCap.LegendText = "Cap WTT";
        var cCapLine = plt.Add.Line(0, caps.CfdMegaAuHoursPerYear, x1, caps.CfdMegaAuHoursPerYear);
        cCapLine.LinePattern = LinePattern.Dotted;
        cCapLine.LegendText = "Cap CFD";
        plt.ShowLegend();
        plt.Axes.AutoScale();
        _plot.Refresh();
    }

    [RelayCommand]
    private Task AddUsageAsync()
    {
        _ledger.Record(new AtrUsageEntry(DateTimeOffset.UtcNow, WttAdd, CfdAdd));
        RefreshSummary();
        RenderPlot();
        return Task.CompletedTask;
    }

    [RelayCommand]
    private Task SeedDemoAsync()
    {
        DateTimeOffset yearStart = new(DateTime.UtcNow.Year, 1, 1, 0, 0, 0, TimeSpan.Zero);
        for (int i = 0; i < 8; i++)
        {
            _ledger.Record(new AtrUsageEntry(
                yearStart.AddDays(i * 14),
                WindTunnelHours: 3 + i * 0.4,
                CfdMegaAuHours: 10 + i * 2));
        }

        RefreshSummary();
        RenderPlot();
        return Task.CompletedTask;
    }
}
