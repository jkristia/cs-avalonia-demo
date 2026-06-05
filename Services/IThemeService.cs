using Avalonia.Styling;

namespace Nimbus.Services;

/// <summary>Controls the application-wide light/dark/system theme.</summary>
public interface IThemeService
{
    ThemeVariant Current { get; }
    void SetTheme(ThemeVariant variant);
}
