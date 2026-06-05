using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace Nimbus.Services;

public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _provider;
    private IReadOnlyList<IPage>? _pages;
    private Dictionary<string, IPage>? _byKey;
    private IPage? _current;

    // Pages are resolved lazily (not in the constructor) so that this singleton can be
    // built before the page view models that depend on it — that breaks the
    // NavigationService -> DashboardViewModel -> NavigationService construction cycle.
    public NavigationService(IServiceProvider provider)
    {
        _provider = provider;
    }

    public IReadOnlyList<IPage> Pages => EnsureLoaded().pages;

    public IPage? Current
    {
        get
        {
            EnsureLoaded();
            return _current;
        }
        private set => _current = value;
    }

    public event Action? CurrentChanged;

    public void NavigateTo(string key)
    {
        if (EnsureLoaded().byKey.TryGetValue(key, out var page))
        {
            NavigateTo(page);
        }
    }

    public void NavigateTo(IPage page)
    {
        if (ReferenceEquals(_current, page))
        {
            return;
        }

        _current = page;
        CurrentChanged?.Invoke();
    }

    private (IReadOnlyList<IPage> pages, Dictionary<string, IPage> byKey) EnsureLoaded()
    {
        if (_pages is null)
        {
            _pages = _provider.GetServices<IPage>().ToList();
            _byKey = _pages.ToDictionary(p => p.Key, StringComparer.OrdinalIgnoreCase);
            _current ??= _pages.FirstOrDefault();
        }

        return (_pages, _byKey!);
    }
}
