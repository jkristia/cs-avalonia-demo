using System.Collections.Generic;
using Nimbus.Models;

namespace Nimbus.Services;

/// <summary>Supplies the read-only demo data used across the analytics and data pages.</summary>
public interface ISampleDataService
{
    IReadOnlyList<Employee> GetEmployees();
    IReadOnlyList<Metric> GetWeeklyTraffic();
    IReadOnlyList<KpiStat> GetKpis();
}
