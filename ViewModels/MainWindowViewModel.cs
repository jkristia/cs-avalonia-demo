using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nimbus.Services;

namespace Nimbus.ViewModels;

/// <summary>The application shell: a sidebar of pages plus the hosted current page.
/// It is a thin coordinator over <see cref="INavigationService"/>.</summary>
public sealed partial class MainWindowViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;
    private bool _syncing;

    public MainWindowViewModel(INavigationService navigation)
    {
        _navigation = navigation;
        _navigation.CurrentChanged += OnCurrentChanged;
        _selectedPage = navigation.Current;
        _currentPage = navigation.Current;
    }

    public IReadOnlyList<IPage> Pages => _navigation.Pages;

    /// <summary>Bound to the hosted content; the ViewLocator turns it into a view.</summary>
    [ObservableProperty]
    private IPage? _currentPage;

    /// <summary>Two-way bound to the sidebar selection.</summary>
    [ObservableProperty]
    private IPage? _selectedPage;

    partial void OnSelectedPageChanged(IPage? value)
    {
        if (_syncing || value is null)
        {
            return;
        }
        _navigation.NavigateTo(value);
    }

    [RelayCommand]
    private void GoHome() => _navigation.NavigateTo("dashboard");

    private void OnCurrentChanged()
    {
        _syncing = true;
        CurrentPage = _navigation.Current;
        SelectedPage = _navigation.Current;
        _syncing = false;
    }
}
