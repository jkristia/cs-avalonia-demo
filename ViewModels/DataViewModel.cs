using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Nimbus.Models;
using Nimbus.Services;

namespace Nimbus.ViewModels;

/// <summary>Data page built around the Avalonia DataGrid, with a live text filter.</summary>
public sealed partial class DataViewModel : PageViewModelBase
{
    private readonly IReadOnlyList<Employee> _all;

    public DataViewModel(ISampleDataService data)
    {
        _all = data.GetEmployees();
        Employees = new ObservableCollection<Employee>(_all);
    }

    public override string Key => "data";
    public override string Title => "Data";
    public override string Description => "A sortable, filterable data grid.";
    public override string Icon => "📊";
    public override string Accent => "#6C5CE7";

    public ObservableCollection<Employee> Employees { get; }

    [ObservableProperty]
    private string _filter = string.Empty;

    public int Count => Employees.Count;

    partial void OnFilterChanged(string value)
    {
        var query = value?.Trim() ?? string.Empty;
        var matches = string.IsNullOrEmpty(query)
            ? _all
            : _all.Where(e =>
                e.Name.Contains(query, System.StringComparison.OrdinalIgnoreCase) ||
                e.Department.Contains(query, System.StringComparison.OrdinalIgnoreCase) ||
                e.Role.Contains(query, System.StringComparison.OrdinalIgnoreCase));

        Employees.Clear();
        foreach (var e in matches)
        {
            Employees.Add(e);
        }
        OnPropertyChanged(nameof(Count));
    }
}
