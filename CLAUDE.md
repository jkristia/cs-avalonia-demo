# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Nimbus is an Avalonia UI (12.x) showcase desktop app on .NET 10 — a "command center"
with a sidebar shell, a dashboard of navigating tiles, and a tour of common controls.
The `README.md` is the canonical overview (pages, stack, architecture); this file
captures the build/run mechanics and conventions that aren't obvious from a single file.

## Build & run

```bash
dotnet build                 # compile
dotnet run                   # quick build/smoke-test only (see caveat below)
./build-macos-app.sh         # the real way to run on macOS: packages Nimbus.app and `open`s it
```

There is no `.sln` — `Nimbus.csproj` is the single project. There are no tests.

**macOS run caveat:** a bare `dotnet run` binary launches as a background/accessory
process — no Dock icon, won't appear in Cmd-Tab, and the window often won't come to
the front, so it can look like nothing happened. Use `./build-macos-app.sh` (or
`open Nimbus.app` after a build) whenever you actually need to see/interact with the
window. The script does a `dotnet publish -c Release` for the host `osx-<arch>` RID
(self-contained false, app host on) and hand-assembles the `.app` bundle + `Info.plist`.

## Architecture conventions

MVVM with a strict UI/backend split (`CommunityToolkit.Mvvm` + `Microsoft.Extensions.DependencyInjection`).
See `README.md` for the directory map. Key rules to follow when editing:

- **DI composition root is `App.axaml.cs` (`ConfigureServices`)** — the *only* place that
  references concrete types. Everything else depends on interfaces. New backend service →
  add an interface in `Services/` and register it here. New page → register the concrete
  `XxxViewModel` as a singleton, then re-surface it as `IPage` (the order of the `IPage`
  registrations is the sidebar/dashboard order).

- **View resolution is convention-based via `ViewLocator.cs`**: a view model's type name
  maps to its view by replacing `ViewModel` → `View` (e.g. `TasksViewModel` →
  `TasksView`). Both must live in the matching namespace or the locator shows
  "Not Found". Don't wire views to view models manually. `AvaloniaUseCompiledBindingsByDefault`
  is on, so XAML bindings need an `x:DataType`.

- **Navigation is a service, not view-to-view coupling.** Call
  `INavigationService.NavigateTo(key)`; the shell (`MainWindowViewModel`) observes
  `CurrentChanged` and swaps the hosted page. View models never reference each other,
  a `Window`, or any `Control`. Every page derives from `PageViewModelBase`, which
  implements `IPage` (Key/Title/Icon/Accent/ShowOnDashboard metadata used by both
  sidebar and dashboard tiles).

- **`NavigationService` resolves pages lazily** (in `EnsureLoaded`, not its constructor)
  on purpose — it breaks the `NavigationService → DashboardViewModel → NavigationService`
  construction cycle. Keep page enumeration lazy if you touch this.

- **Theming is a service too** (`IThemeService`). `App.axaml` defines a theme-aware
  palette via `ThemeDictionaries` (`Light`/`Dark`); reference those resources rather
  than hard-coding colors so surfaces adapt to the Settings theme switch.

- View models carry no Avalonia view types; converters in `Converters/Converters.cs`
  and shared styles in `Styles/Controls.axaml` handle view-side concerns.
