using System.Collections.Generic;
using System.Linq;
using Nimbus.Models;
using Nimbus.Services;

namespace Nimbus.ViewModels;

/// <summary>Analytics page: KPI cards, a hand-drawn bar chart and progress indicators.</summary>
public sealed partial class AnalyticsViewModel : PageViewModelBase
{
    private const double ChartHeight = 200;

    public AnalyticsViewModel(ISampleDataService data)
    {
        Kpis = data.GetKpis();

        var traffic = data.GetWeeklyTraffic();
        var max = traffic.Max(m => m.Value);
        Bars = traffic
            .Select(m => new Bar(m.Label, m.Value, m.Value / max * ChartHeight))
            .ToList();

        Goals =
        [
            new Goal("Sprint completion", 0.72),
            new Goal("Test coverage", 0.86),
            new Goal("Customer satisfaction", 0.94),
            new Goal("Docs written", 0.41),
        ];
    }

    public override string Key => "analytics";
    public override string Title => "Analytics";
    public override string Description => "Charts, KPIs and progress at a glance.";
    public override string Icon => "📈";
    public override string Accent => "#0984E3";

    public IReadOnlyList<KpiStat> Kpis { get; }
    public IReadOnlyList<Bar> Bars { get; }
    public IReadOnlyList<Goal> Goals { get; }
}

/// <summary>One column in the bar chart, with its pixel height precomputed in the VM.</summary>
public sealed record Bar(string Label, double Value, double Height);

public sealed record Goal(string Name, double Fraction)
{
    public string Percent => Fraction.ToString("P0");
}
