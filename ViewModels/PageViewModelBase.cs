using Nimbus.Services;

namespace Nimbus.ViewModels;

/// <summary>Base for every full-screen page. Carries the navigation metadata
/// (<see cref="IPage"/>) so the shell, sidebar and dashboard can present it uniformly.</summary>
public abstract class PageViewModelBase : ViewModelBase, IPage
{
    public abstract string Key { get; }
    public abstract string Title { get; }
    public abstract string Description { get; }
    public abstract string Icon { get; }
    public virtual string Accent => "#6C5CE7";
    public virtual bool ShowOnDashboard => true;
}
