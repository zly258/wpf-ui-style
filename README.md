<h1 align="center">WPF UI Skills</h1>

<p align="center"><b>Build consistent, compact engineering desktop UIs with WPF/XAML resource dictionaries and AI coding skills: layout rules, state contracts, previews and automated checks.</b></p>

<p align="center">
  <a href="./README.md">English</a> | <a href="./README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/WPF-XAML-3776AB?style=flat-square" alt="WPF XAML"> <img src="https://img.shields.io/badge/.NET-4.8%20%7C%208%2B-3776AB?style=flat-square" alt=".NET Framework 4.8 and .NET 8+"> <img src="https://img.shields.io/badge/Checks-Python%203-3776AB?style=flat-square" alt="Python 3 verification scripts"> <img src="https://img.shields.io/badge/Platform-Windows-4B5563?style=flat-square" alt="Windows"> <a href="./docs/README.md"><img src="https://img.shields.io/badge/Docs-Reference-4F46E5?style=flat-square" alt="Documentation"></a>
</p>

`wpf-ui-style` packages executable WPF resource dictionaries, explicit foreground/background state contracts, anti-truncation layout rules, a runnable Preview Case Center, and static/runtime quality gates into one repository that works both as a drop-in WPF theme and as an installable AI agent skill (`SKILL.md`).

## Highlights

| Highlight | Why it matters |
|---|---|
| Compact flat Material Design 3 sizing | Three density profiles: Compact (control height 26 / small 24 / large 32 px, table row 24 px, header 26 px), Medium default (30 / 26 / 36 px, row 28 px, header 30 px), and Relaxed (34 / 30 / 40 px, row 32 px, header 34 px) driven by `{DynamicResource Layout.*}`, plus runtime light/dark theme switching (`Theme/Tokens.Dark.xaml`); primary color `#2563A8`, secondary buttons use a tonal light-blue fill without outline. |
| Explicit control state contracts and WCAG AA contrast | Every state transition declares both `Background` and `Foreground`, bans `Opacity` for disabled states, and enforces contrast ratios (body text >= 4.5:1, borders/icons/disabled text >= 3:1) checked by `tools/ContrastCheck.py`. |
| Anti-truncation and stable-height layout rules | Prevents clipped labels, stretched multiline inputs, unclickable input whitespace, and `TabControl` height jumps in `SizeToContent="Height"` windows, enforced by `tools/LayoutCheck.py`. |
| Runnable Preview Case Center | Includes 10 interactive `UserControl` case views in `preview/Views`, supporting off-screen PNG rendering and DPI scale testing. |
| Automated quality gate and multi-client skill installer | Combines Python 3 standard-library static checks, xUnit contract tests (`tests/WpfStyleContractTests.csproj`), click-state UI tests (`tools/UiTest.py`), and `install.ps1` for major AI coding clients. |
| Zero third-party UI dependencies | Targets both .NET Framework 4.8 and .NET 8+ using standard WPF controls only, suitable for standalone desktop apps and host-embedded engineering plugins. |

## Architecture

```mermaid
flowchart TB
    AI["SKILL.md and design rules"]
    Theme["Theme.xaml / tokens"]
    Controls["WPF controls and density"]
    Preview["Preview case center"]
    QA["Layout, contrast and UI tests"]
    AI --> Theme
    Theme --> Controls
    Controls --> Preview
    Controls --> QA
    Preview --> QA
```

- **Resource merge order**: `Tokens.xaml` provides colors, typography, radii, and fallback sizes. Control dictionaries (`Controls.xaml`, `DataControls.xaml`, `Icons.xaml`, `Extras.xaml`) resolve sizing through `{DynamicResource Layout.*}`, and `Density.*.xaml` is merged last to supply the selected size profile (`Density.Medium.xaml` by default; swap in `Density.Compact.xaml` or `Density.Relaxed.xaml`, or merge them at runtime). `Theme/Tokens.Dark.xaml` is a drop-in key-aligned dark palette for dark host applications.

## Usage Example

The Preview Case Center (`preview/`) links directly to `Theme/` and demonstrates all standard layouts, interactive states.

Run the interactive Preview Case Center or export an off-screen PNG:

```bash
dotnet run --project preview
dotnet run --project preview -- -window home -page workbench
dotnet run --project preview -- -window editable-table -shot out/table.png -scale 1.5
dotnet run --project preview -- -theme dark
```

### Preview Case Center Overview

Sidebar category navigation, and specification summary.

![Preview Case Center overview showing sidebar navigation and case cards](./docs/images/overview.png)

### Editable DataGrid and Batch Actions

Header select-all and row checkbox binding, single-click inline edit/dropdown cells, right-aligned numeric values, status badges, expandable row details, and a neutral disabled state on batch danger actions when zero rows are selected.

![Editable DataGrid with batch toolbar, status badges, and pagination footer](./docs/images/editable-table.png)

### Three-Pane Engineering Workbench

Feature tree with quick filter on the left, viewport and parameter table with `GridSplitter` in the center, property inspector on the right, and bottom status bar.

![Three-pane engineering workbench layout with feature tree and property inspector](./docs/images/workbench.png)

### Operations Dashboard and Multi-Step Wizard

Four KPI metric cards with live task queue and alert table (`dashboard`), alongside a multi-step wizard dialog (`wizard`) using single-layer panel switching to avoid tab height jumps.

| Operations Dashboard (`dashboard`) | Multi-Step Wizard (`wizard`) |
|---|---|
| ![Operations dashboard with KPI cards and task queue](./docs/images/dashboard.png) | ![Multi-step engineering wizard dialog](./docs/images/wizard.png) |

### Dual-Pane Diff Compare and Dense Settings Form

Side-by-side independent scroll panes with a fixed-height read-only log stream (`compare`), and a compact three-column parameter grid (`settings`).

| Dual-Pane Diff Compare (`compare`) | Dense Settings Form (`settings`) |
|---|---|
| ![Dual-pane diff comparison view with fixed-height log stream](./docs/images/compare.png) | ![Dense three-column settings form](./docs/images/settings.png) |

## Quick Install

### Prerequisites

- **WPF application / preview**: Windows with .NET Framework 4.8 or .NET 8+ SDK (`preview/WpfStylePreview.csproj` targets `net8.0-windows`; `tests/WpfStyleContractTests.csproj` targets `net8.0`).
- **Verification scripts**: Python 3 (standard library only, no `pip install` required). PowerShell `.ps1` wrappers auto-detect `py -3`, `python3`, or `python`.
- **Skill installer**: PowerShell (`pwsh` or Windows PowerShell) with zero external dependencies.

### Option 1: Install as an AI Coding Skill

Clone the repository and run `install.ps1` to install `wpf-ui-style` into detected AI coding clients (or write project-level skill/rule files):

```powershell
git clone https://github.com/zly258/wpf-ui-style.git
cd wpf-ui-style

pwsh ./install.ps1 -Detect
pwsh ./install.ps1 -Scope Global -Clients auto
```

For project-level installation that can be committed for a team:

```powershell
pwsh ./install.ps1 -Scope Project -Root "D:/Demo/YourApp" -Clients all
```

See [INSTALL.md](./INSTALL.md) for all supported clients, rule-file fallbacks, cleanup flags, and uninstall instructions.

### Option 2: Add the WPF Theme to a Project

Copy `Theme/` into your WPF project (or link the XAML files from a shared UI assembly as shown in [preview/WpfStylePreview.csproj](./preview/WpfStylePreview.csproj)), then merge `Theme/Theme.xaml` into your resource dictionary.

## Quick Start

### 1. Merge the Theme Dictionary

In a standard WPF application (`App.xaml`):

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary
                Source="pack://application:,,,/YourAssembly;component/Theme/Theme.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

In a CAD/engineering plugin without `App.xaml`, merge before `InitializeComponent()` in the window constructor:

```csharp
public static void Apply(Window window)
{
    window.Resources.MergedDictionaries.Add(new ResourceDictionary
    {
        Source = new Uri(
            "pack://application:,,,/YourAssembly;component/Theme/Theme.xaml",
            UriKind.Absolute)
    });
}
```

Replace `YourAssembly` with the assembly name that actually contains the `Theme/` files.

### 2. Use Implicit and Variant Styles

Core controls (`Button`, `TextBox`, `PasswordBox`, `ComboBox`, `CheckBox`, `RadioButton`, `GroupBox`, `TabControl`, `ListBox`, `DataGrid`, `TreeView`, etc.) are styled implicitly. Apply explicit keys only for variants:

```xml
<Button Content="Save" Style="{StaticResource Button.Primary}" />
<Button Content="Cancel" />
<TextBox Text="{Binding Name}" />
<GroupBox Header="Options">
    <StackPanel>
        <CheckBox Content="Enable glossary" />
        <ComboBox SelectedIndex="0">
            <ComboBoxItem Content="Replace source" />
            <ComboBoxItem Content="Append translation" />
        </ComboBox>
    </StackPanel>
</GroupBox>
```

### 3. Run the Automated Verification Pipeline

Run these checks after modifying theme files or business XAML:

```bash
python tools/LayoutCheck.py --root . --theme-dir Theme
python tools/ContrastCheck.py
dotnet test tests/WpfStyleContractTests.csproj
dotnet build preview/WpfStylePreview.csproj
python tools/UiTest.py --all --test-clicks
```

## Commands

**Security:** Review source and referenced assets before running scripts, builds or tests; they can execute code. External XAML is trusted-code execution, not a sandbox. Only use the explicit trust flag after the user authorizes that reviewed file; otherwise use the static layout check.



| Task | Command | Notes |
|---|---|---|
| Detect local AI clients | `pwsh ./install.ps1 -Detect` | Lists installed clients and stale skill installations |
| Install skill globally | `pwsh ./install.ps1 -Scope Global -Clients auto` | Installs to verified local clients; does not clean by default |
| Clean stale client installs | `pwsh ./install.ps1 -Cleanup` | Removes only unchanged manifest-owned files; use -DryRun to preview |
| Run layout anti-pattern check | `python tools/LayoutCheck.py --root . --theme-dir Theme` | Exits non-zero on errors; add `--strict` to fail on warnings |
| Run WCAG contrast check | `python tools/ContrastCheck.py` | Verifies foreground/background pairs defined in `Theme/Tokens.xaml` |
| Run PowerShell check wrappers | `pwsh ./tools/LayoutCheck.ps1 -Root "D:/Demo/YourApp"` | Auto-detects `py -3` / `python3` / `python`; same for `ContrastCheck.ps1` |
| Run xUnit contract tests | `dotnet test tests/WpfStyleContractTests.csproj` | Verifies theme token and style invariants |
| Launch Preview Case Center | `dotnet run --project preview` | Supports `-window`, `-page`, `-shot`, `-scale`, `-all`, `-theme` |
| Run UI click-state tests | `python tools/UiTest.py --all --test-clicks` | Off-screen renders views, simulates clicks, and asserts state transitions |
| Render a single XAML file | `python tools/UiTest.py --trust-xaml --xaml preview/Views/SafeFormView.xaml --shot .tmp-shots/verify.png` | Dynamically loads and renders a XAML view to PNG |

## Configuration and Integrations

### Size Tokens

Three density profiles: `Theme/Density.Compact.xaml` (compact), `Theme/Density.Medium.xaml` (default), and `Theme/Density.Relaxed.xaml` (relaxed), selected via `Theme/Theme.Compact.xaml` / `Theme/Theme.xaml` / `Theme/Theme.Relaxed.xaml` or by merging the density file at runtime. Colors, font sizes, and the 16 px `CheckBox`/`RadioButton` target size are defined in `Tokens.xaml`; the dark palette lives in `Theme/Tokens.Dark.xaml`.

| Token | Compact | Medium (default) | Relaxed |
|---|---:|---:|---:|
| `Layout.ControlHeight` | 26 | 30 | 34 |
| `Layout.ControlHeight.Small` | 24 | 26 | 30 |
| `Layout.ControlHeight.Large` | 32 | 36 | 40 |
| `Layout.RowHeight` | 24 | 28 | 32 |
| `Layout.HeaderHeight` | 26 | 30 | 34 |
| `Layout.TabPadding` | 10,4 | 12,6 | 16,8 |
| `Layout.ButtonPadding` | 10,0 | 12,0 | 16,0 |
| `Layout.WindowPadding` | 8 | 12 | 16 |
| `Layout.FormRowMargin` | 0,2 | 0,3 | 0,5 |

### Core Design Rules

- **Pair Background with Foreground**: Every state trigger that changes `Background` must also set `Foreground` (and `BorderBrush` when applicable).
- **No `Opacity` for disabled states**: Use `Brush.Control.Disabled`, `Brush.Text.Disabled`, and `Brush.Border`.
- **Inherit `TextBlock` foreground**: Implicit `TextBlock` binds to ancestor `(TextElement.Foreground)` so white text on `Button.Primary` is never overridden.
- **White text on dark surfaces only**: Permitted only on `Accent*`, `Danger*`, and `Tooltip.Background`. Hover and selected list/combo items always use light fills with dark text, with `MultiTrigger` handling `IsSelected + IsMouseOver`.
- **No hardcoded literals in business XAML**: Use `Brush.*`, `FontSize.*`, and `Layout.*` tokens instead of `#RRGGBB`, local `FontFamily`, or hardcoded control heights.
- **Safe layout and stable tabs**: Use `Auto` + `MinWidth` for label columns, `*` + `MinWidth` for input columns, `ToolTip` on any ellipsized text, and fixed `Height` on any `TabControl` inside a `SizeToContent="Height"` window.

## Documentation

| Topic | What it covers | Link |
|---|---|---|
| Skill installation and clients | Installer parameters, supported AI clients, verification, and uninstall | [INSTALL.md](./INSTALL.md) |
| Agent execution specification | Mandatory rules R1-R17, token tables, verification pipeline, and checklist | [SKILL.md](./SKILL.md) |
| Theme integration guide | Resource dictionary responsibilities, merge order, plugin loader, and troubleshooting | [Theme/README.md](./Theme/README.md) |
| Documentation index | Full map of specification docs and common validation commands | [docs/README.md](./docs/README.md) |
| Design tokens | Color palette, typography scale, spacing, and corner radii | [docs/01-design-tokens.md](./docs/01-design-tokens.md) |
| Control state matrix | Normal, Hover, Pressed, Focused, Selected, and Disabled token combinations | [docs/02-control-states.md](./docs/02-control-states.md) |
| Layout specification | Anti-truncation forms, narrow/wide alignment, scroll protection, and tabs | [docs/03-layout.md](./docs/03-layout.md) |
| Common pitfalls | Symptom-to-fix reference for recurring WPF styling bugs | [docs/04-common-pitfalls.md](./docs/04-common-pitfalls.md) |
| Accessibility and contrast | Measured WCAG contrast ratios and contrast rules | [docs/05-accessibility-contrast.md](./docs/05-accessibility-contrast.md) |
| Testing and verification | Static checks, xUnit contract tests, and manual verification matrix | [docs/07-testing.md](./docs/07-testing.md) |
| Vector icon system | 24x24 Material Symbols geometry contract and icon button rules | [docs/09-icon-system.md](./docs/09-icon-system.md) |
| Quick reference and snippets | One-page cheatsheet and copyable XAML snippets | [references/cheatsheet.md](./references/cheatsheet.md) / [references/xaml-snippets.md](./references/xaml-snippets.md) |
| Preview app | Preview Case Center views and CLI options | [preview/README.md](./preview/README.md) |
| Verification scripts | Script architecture, exit codes, and `LayoutCheck` / `UiTest` options | [tools/README.md](./tools/README.md) |
| Third-party notices | Apache 2.0 attribution for Google Material Symbols geometries in `Theme/Icons.xaml` | [NOTICE.md](./NOTICE.md) |

## License

Original repository code and documentation are licensed under [MIT](./LICENSE). Third-party material, vendor SDKs and trademarks remain subject to their respective terms. See [NOTICE.md](./NOTICE.md) for Apache-2.0 icon data.
