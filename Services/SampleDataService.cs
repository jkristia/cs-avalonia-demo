using System;
using System.Collections.Generic;
using Nimbus.Models;

namespace Nimbus.Services;

public sealed class SampleDataService : ISampleDataService
{
    public IReadOnlyList<Employee> GetEmployees() => new List<Employee>
    {
        new() { Name = "Ada Lovelace",   Department = "Engineering", Role = "Principal Engineer", Salary = 182_000m, StartDate = new DateTime(2018, 3, 12), IsActive = true },
        new() { Name = "Alan Turing",    Department = "Research",    Role = "Research Lead",       Salary = 175_000m, StartDate = new DateTime(2016, 7, 1),  IsActive = true },
        new() { Name = "Grace Hopper",   Department = "Engineering", Role = "Staff Engineer",      Salary = 168_000m, StartDate = new DateTime(2019, 11, 4), IsActive = true },
        new() { Name = "Katherine Johnson", Department = "Data",     Role = "Data Scientist",      Salary = 154_000m, StartDate = new DateTime(2020, 1, 20), IsActive = true },
        new() { Name = "Linus Pauling",  Department = "Research",    Role = "Researcher",          Salary = 142_000m, StartDate = new DateTime(2021, 5, 17), IsActive = false },
        new() { Name = "Marie Curie",    Department = "Research",    Role = "Senior Researcher",   Salary = 160_000m, StartDate = new DateTime(2017, 9, 9),  IsActive = true },
        new() { Name = "Nikola Tesla",   Department = "Design",      Role = "Systems Designer",    Salary = 138_000m, StartDate = new DateTime(2022, 2, 28), IsActive = true },
        new() { Name = "Rosalind Franklin", Department = "Data",     Role = "Data Engineer",       Salary = 149_000m, StartDate = new DateTime(2020, 8, 3),  IsActive = false },
        new() { Name = "Tim Berners-Lee", Department = "Engineering", Role = "Architect",          Salary = 178_000m, StartDate = new DateTime(2015, 4, 22), IsActive = true },
    };

    public IReadOnlyList<Metric> GetWeeklyTraffic() => new List<Metric>
    {
        new() { Label = "Mon", Value = 420 },
        new() { Label = "Tue", Value = 560 },
        new() { Label = "Wed", Value = 380 },
        new() { Label = "Thu", Value = 710 },
        new() { Label = "Fri", Value = 650 },
        new() { Label = "Sat", Value = 280 },
        new() { Label = "Sun", Value = 190 },
    };

    public IReadOnlyList<KpiStat> GetKpis() => new List<KpiStat>
    {
        new() { Title = "Active Users",  Value = "12,480", Trend = "+8.2%",  IsPositive = true },
        new() { Title = "Revenue",       Value = "$48.2k", Trend = "+3.1%",  IsPositive = true },
        new() { Title = "Churn",         Value = "1.4%",   Trend = "-0.6%",  IsPositive = true },
        new() { Title = "Open Tickets",  Value = "37",     Trend = "+12",    IsPositive = false },
    };
}
