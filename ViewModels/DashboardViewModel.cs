using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Nimbus.Models;
using Nimbus.Services;

namespace Nimbus.ViewModels;

/// <summary>The landing page: a grid of tiles that navigate to the feature pages,
/// plus a row of headline KPI cards.</summary>
public sealed partial class DashboardViewModel : PageViewModelBase
{
    private readonly INavigationService _navigation;

    public DashboardViewModel(INavigationService navigation, ISampleDataService data)
    {
        _navigation = navigation;
        Kpis = data.GetKpis();
    }

    public override string Key => "dashboard";
    public override string Title => "Dashboard";
    public override string Description => "Your command center at a glance.";
    public override string Icon => "🏠";
    public override bool ShowOnDashboard => false;

    public string Greeting => $"Good {TimeOfDay()}, Jesper";
    public string Today => DateTime.Now.ToString("dddd, MMMM d");

    public IReadOnlyList<KpiStat> Kpis { get; }

    /// <summary>The pages reachable from the dashboard, rendered as clickable tiles.</summary>
    public IReadOnlyList<IPage> Tiles =>
        _navigation.Pages.Where(p => p.ShowOnDashboard).ToList();

    [RelayCommand]
    private void OpenTile(IPage page) => _navigation.NavigateTo(page);

    private static string TimeOfDay()
    {
        var h = DateTime.Now.Hour;
        return h < 12 ? "morning" : h < 18 ? "afternoon" : "evening";
    }
}
