# Nimbus — an Avalonia demo app

A small **Avalonia UI** showcase app: a personal "command center" with a sidebar,
a dashboard of tiles that navigate to feature pages, and a tour of common Avalonia
controls and editors. Light/dark/system theming included.

Built to run entirely from the terminal / VS Code on macOS — no Visual Studio required.

![Nimbus dashboard](docs/screenshot.png)

## Run it (macOS)

```bash
./build-macos-app.sh      # builds Nimbus.app and opens it
```

This packages the app as a `.app` bundle and launches it with `open`, so it shows up
as a real windowed app with a Dock icon and proper focus.

> **Why not just `dotnet run`?** On macOS a bare binary started from the terminal runs
> as a *background/accessory* process — it has no Dock icon, won't appear in Cmd-Tab,
> and its window usually won't come to the front, so it looks like "nothing happened".
> `dotnet run` still works for a quick build/smoke-test, but use the script (or
> `open Nimbus.app`) when you actually want to see and use the window.

For live XAML reload while editing, install the **Avalonia for VS Code** extension and
use its previewer.

## What it demonstrates

| Page       | Controls / ideas on show |
|------------|--------------------------|
| Dashboard  | Clickable **tiles** that navigate, KPI stat cards, hover animations |
| Tasks      | `ListBox`, `CheckBox`, `ComboBox`, add/remove commands, live counts |
| Analytics  | Hand-drawn bar chart, `ProgressBar` goals, KPI cards |
| Editors    | `TextBox`, `AutoCompleteBox`, `ComboBox`, `NumericUpDown`, `Slider`, `DatePicker`, `TimePicker`, `ToggleSwitch`, `CheckBox`, `RadioButton` + a live two-way-bound preview |
| Data       | `DataGrid` with sorting and a live text filter |
| Settings   | Light / Dark / System **theme switch**, preference toggles |

## Architecture — UI separated from backend

```
Models/        Plain domain types (TaskItem, Employee, Metric…)
Services/      Backend logic behind interfaces:
                 ITaskService        – task CRUD (in-memory)
                 ISampleDataService  – demo data
                 IThemeService       – applies light/dark/system
                 INavigationService  – "which page is shown" (single source of truth)
ViewModels/    UI state & commands (CommunityToolkit.Mvvm). No Avalonia view types.
Views/         XAML only. Resolved from view models by the convention-based ViewLocator
               (XxxViewModel -> XxxView).
Styles/        Shared control styles (cards, tiles, typography).
Converters/    Small IValueConverters (hex->brush, equality for radio groups…).
App.axaml.cs   Composition root — the one place that wires concrete types via DI.
```

Key points:

- **Navigation** is a service. Dashboard tiles and the sidebar both just call
  `INavigationService.NavigateTo(...)`; the shell observes `CurrentChanged` and swaps
  the hosted page. View models never reference each other or any `Window`/`Control`.
- **Theming** is a service too; `App.axaml` defines a theme-aware palette
  (`ThemeDictionaries` for `Light`/`Dark`) so every surface adapts automatically.
- **Dependency injection** (`Microsoft.Extensions.DependencyInjection`) registers each
  page once and surfaces it as `IPage`, so the nav service and sidebar enumerate pages
  without knowing concrete types.

## Stack

- .NET 10, Avalonia 12, Fluent theme, Inter font
- CommunityToolkit.Mvvm (source-generated observable properties & commands)
- Avalonia.Controls.DataGrid
