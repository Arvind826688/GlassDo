# Spec — Backend Services & Interfaces (spec-backend)

Components, services, build configuration, and packaging.

## 1. Application structure

| File/Dir | Role |
|---|---|
| `App.xaml(.cs)` | WinUI app entry, resource dictionary, window activation |
| `MainWindow` concept | navigation host (pages) |
| `Views/` | 8 XAML pages + code-behind (navigation only) |
| `ViewModels/` | 5 MVVM view models |
| `Models/` | 4 model classes |
| `Services/` | FileService, TrayIconService |
| `Styles/Styles.xaml` | shared resource dictionary |
| `app.manifest` | DPI/OS declarations |

## 2. Project configuration (`GlassDo.csproj`)

| Property | Value | Why |
|---|---|---|
| TFM | `net8.0-windows10.0.22621.0` (min 10.0.17763) | WinUI 3 requirements |
| `UseWinUI` | true | WinUI 3 |
| `WindowsAppSDKSelfContained` | true | no installed-runtime requirement |
| `WindowsPackageType` | None | **unpackaged** — EXE + self-contained WinAppSDK, no MSIX |
| Platforms/RIDs | x86, x64, ARM64 | full Windows coverage |
| `LangVersion` | 12.0 | C# 12 |
| Packages | CommunityToolkit.Mvvm 8.2.2, Microsoft.WindowsAppSDK 1.6.240923002, Microsoft.Windows.SDK.BuildTools | the entire dependency set |

## 3. Services

### FileService
- Three files under `%LOCALAPPDATA%\GlassDo\` (created at construction).
- Async read/write; missing ⇒ defaults; exceptions ⇒ defaults/empty.
- Import/export with GUID reset and completion-state clearing.
- Default routines seeded on first run.

### TrayIconService
- System tray integration (icon + presence) — the app lives in the tray when
  closed to the tray.

## 4. Views

| Page | Purpose |
|---|---|
| LibraryPage | routine grid/list with icons, durations, recurrence labels |
| PlayerPage | full-screen step timer + controls |
| CompactPlayerPage / CompactLibraryPage | always-on-top transparent mini variants |
| EditRoutinePage | create/edit routines (title/icon/steps/durations/recurrence) |
| HistoryPage | completion log |
| SettingsPage | transparency, always-on-top, options |

## 5. Build & CI

| Command | Where |
|---|---|
| `dotnet build GlassDo.csproj -c Release` | CI gate (windows-latest) — [spec-ci.md](spec-ci.md) |
| `dotnet run --project GlassDo.csproj` | local run |
| `build-installer.ps1` | publish + Inno Setup packaging helper |

## 6. Packaging (`GlassDo.iss`, `build-installer.ps1`)

Inno Setup installs the published (self-contained) output. The
`build-installer.ps1` script automates publish + Inno compile — the release
flow ([spec-delivery.md](spec-delivery.md) §5).

## 7. Configuration surface

| Knob | Where |
|---|---|
| Transparency / always-on-top / options | settings.json via SettingsViewModel |
| Data | three JSON files in LocalAppData |
| No env vars, no CLI args | desktop app contract ([decisions.md](decisions.md) ADR-GD-1) |

## 8. Observability

No logging — exceptions in FileService fall back silently (documented
trade-off, [spec-errors.md](spec-errors.md) §3); UI failures surface as
WinUI unhandled-exception dialogs. A file-log option is a candidate, not
promised.
