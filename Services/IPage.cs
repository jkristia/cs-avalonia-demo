namespace Nimbus.Services;

/// <summary>Navigation metadata implemented by every full-screen page view model.
/// Declared in the service layer so navigation never has to reference concrete view models.</summary>
public interface IPage
{
    /// <summary>Stable identifier used to navigate to this page.</summary>
    string Key { get; }
    string Title { get; }
    string Description { get; }
    /// <summary>Emoji glyph shown on the sidebar and dashboard tile.</summary>
    string Icon { get; }
    /// <summary>Accent colour (hex) for the page's dashboard tile.</summary>
    string Accent { get; }
    /// <summary>Whether the page should appear as a tile on the dashboard.</summary>
    bool ShowOnDashboard { get; }
}
