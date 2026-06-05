using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Nimbus.Services;
using Nimbus.ViewModels;
using Nimbus.Views;

namespace Nimbus;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = ConfigureServices();

            desktop.MainWindow = new MainWindow
            {
                DataContext = services.GetRequiredService<MainWindowViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Composition root: the one place that knows about concrete types.
    /// Everything else depends on interfaces, keeping UI and backend decoupled.</summary>
    private static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // Backend / domain services.
        services.AddSingleton<ITaskService, TaskService>();
        services.AddSingleton<ISampleDataService, SampleDataService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<INavigationService, NavigationService>();

        // Pages — registered once as concrete singletons, then surfaced as IPage so the
        // navigation service and sidebar can enumerate them in this order.
        services.AddSingleton<DashboardViewModel>();
        services.AddSingleton<TasksViewModel>();
        services.AddSingleton<AnalyticsViewModel>();
        services.AddSingleton<EditorsViewModel>();
        services.AddSingleton<DataViewModel>();
        services.AddSingleton<SettingsViewModel>();

        services.AddSingleton<IPage>(sp => sp.GetRequiredService<DashboardViewModel>());
        services.AddSingleton<IPage>(sp => sp.GetRequiredService<TasksViewModel>());
        services.AddSingleton<IPage>(sp => sp.GetRequiredService<AnalyticsViewModel>());
        services.AddSingleton<IPage>(sp => sp.GetRequiredService<EditorsViewModel>());
        services.AddSingleton<IPage>(sp => sp.GetRequiredService<DataViewModel>());
        services.AddSingleton<IPage>(sp => sp.GetRequiredService<SettingsViewModel>());

        services.AddSingleton<MainWindowViewModel>();

        return services.BuildServiceProvider();
    }
}
