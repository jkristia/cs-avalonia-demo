using Avalonia;
using Avalonia.Styling;

namespace Nimbus.Services;

/// <summary>Applies a theme variant to the running <see cref="Application"/>.
/// Keeps the "how do we change the theme" detail out of the view models.</summary>
public sealed class ThemeService : IThemeService
{
    public ThemeVariant Current =>
        Application.Current?.RequestedThemeVariant ?? ThemeVariant.Default;

    public void SetTheme(ThemeVariant variant)
    {
        if (Application.Current is { } app)
        {
            app.RequestedThemeVariant = variant;
        }
    }
}
