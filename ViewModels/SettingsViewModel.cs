using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using Nimbus.Services;

namespace Nimbus.ViewModels;

/// <summary>Settings page. Drives the app-wide theme through <see cref="IThemeService"/>.</summary>
public sealed partial class SettingsViewModel : PageViewModelBase
{
    private readonly IThemeService _theme;

    public SettingsViewModel(IThemeService theme)
    {
        _theme = theme;
        _selectedTheme = ThemeOptionFor(theme.Current);
    }

    public override string Key => "settings";
    public override string Title => "Settings";
    public override string Description => "Appearance and preferences.";
    public override string Icon => "⚙️";
    public override string Accent => "#636E72";

    public string[] ThemeOptions { get; } = ["System", "Light", "Dark"];

    [ObservableProperty]
    private string _selectedTheme;

    partial void OnSelectedThemeChanged(string value)
    {
        _theme.SetTheme(value switch
        {
            "Light" => ThemeVariant.Light,
            "Dark" => ThemeVariant.Dark,
            _ => ThemeVariant.Default,
        });
    }

    [ObservableProperty] private bool _compactMode;
    [ObservableProperty] private bool _showAnimations = true;
    [ObservableProperty] private bool _telemetry;

    private static string ThemeOptionFor(ThemeVariant variant) =>
        variant == ThemeVariant.Light ? "Light"
        : variant == ThemeVariant.Dark ? "Dark"
        : "System";
}
