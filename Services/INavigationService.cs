using System;
using System.Collections.Generic;

namespace Nimbus.Services;

/// <summary>Single source of truth for "which page is on screen". View models ask it
/// to navigate; the shell observes <see cref="CurrentChanged"/> to swap the content.</summary>
public interface INavigationService
{
    IReadOnlyList<IPage> Pages { get; }
    IPage? Current { get; }
    event Action? CurrentChanged;
    void NavigateTo(string key);
    void NavigateTo(IPage page);
}
