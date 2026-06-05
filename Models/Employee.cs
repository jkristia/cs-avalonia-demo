using System;

namespace Nimbus.Models;

/// <summary>Sample record displayed in the DataGrid showcase page.</summary>
public sealed class Employee
{
    public required string Name { get; init; }
    public required string Department { get; init; }
    public required string Role { get; init; }
    public decimal Salary { get; init; }
    public DateTime StartDate { get; init; }
    public bool IsActive { get; init; }
}
