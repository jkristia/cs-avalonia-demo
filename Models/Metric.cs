namespace Nimbus.Models;

/// <summary>A labelled value used by the analytics page (e.g. one bar in a chart).</summary>
public sealed class Metric
{
    public required string Label { get; init; }
    public required double Value { get; init; }
}

/// <summary>A headline KPI shown as a stat card.</summary>
public sealed class KpiStat
{
    public required string Title { get; init; }
    public required string Value { get; init; }
    public required string Trend { get; init; }
    public bool IsPositive { get; init; }
}
