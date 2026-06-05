using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Nimbus.ViewModels;

/// <summary>A profile form that showcases the common Avalonia input editors and how
/// two-way bindings feed a live summary. No backend here — it's a control gallery.</summary>
public sealed partial class EditorsViewModel : PageViewModelBase
{
    public override string Key => "editors";
    public override string Title => "Editors";
    public override string Description => "A tour of input controls and editors.";
    public override string Icon => "🎛️";
    public override string Accent => "#E17055";

    public List<string> Countries { get; } =
        ["Denmark", "United States", "Germany", "Japan", "Brazil", "Canada", "Australia"];

    public List<string> RoleSuggestions { get; } =
        ["Engineer", "Designer", "Product Manager", "Researcher", "Data Scientist", "Architect"];

    [ObservableProperty] private string _fullName = "Jesper Kristiansen";
    [ObservableProperty] private string _email = "jesper@example.com";
    [ObservableProperty] private string _country = "Denmark";
    [ObservableProperty] private string _role = "Engineer";
    [ObservableProperty] private decimal _age = 34;
    [ObservableProperty] private double _experience = 8;
    [ObservableProperty] private DateTimeOffset _birthday = new(new DateTime(1990, 6, 5));
    [ObservableProperty] private TimeSpan _focusStart = new(9, 0, 0);
    [ObservableProperty] private bool _newsletter = true;
    [ObservableProperty] private bool _acceptTerms;
    [ObservableProperty] private string _plan = "Pro";

    public string[] Plans { get; } = ["Free", "Pro", "Enterprise"];

    // The summary recomputes whenever any field changes.
    public string Summary =>
        $"{FullName} ({Age:0}) — {Role} from {Country}.\n" +
        $"{Experience:0} yrs experience · {Plan} plan · " +
        $"focus from {FocusStart:hh\\:mm} · " +
        $"newsletter {(Newsletter ? "on" : "off")}.";

    partial void OnFullNameChanged(string value) => OnPropertyChanged(nameof(Summary));
    partial void OnCountryChanged(string value) => OnPropertyChanged(nameof(Summary));
    partial void OnRoleChanged(string value) => OnPropertyChanged(nameof(Summary));
    partial void OnAgeChanged(decimal value) => OnPropertyChanged(nameof(Summary));
    partial void OnExperienceChanged(double value) => OnPropertyChanged(nameof(Summary));
    partial void OnFocusStartChanged(TimeSpan value) => OnPropertyChanged(nameof(Summary));
    partial void OnNewsletterChanged(bool value) => OnPropertyChanged(nameof(Summary));
    partial void OnPlanChanged(string value) => OnPropertyChanged(nameof(Summary));
}
