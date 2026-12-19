# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] — 2026-12-18 (initial implementation)

### Added
- **Models** (`Models/`): `Routine` (Guid id, title, emoji icon, ordered
  steps, recurring schedules with `IsDueToday` and `RecurringDisplay`,
  computed total duration), `RoutineStep` (title + `DurationSeconds`),
  `RoutineHistory` (completion log), `AppSettings` (transparency,
  always-on-top, options).
- **Services** (`Services/`): `FileService` — three JSON files in
  `LocalApplicationData\GlassDo` (routines/settings/history), camelCase +
  string-enum serialization, default routine seeding (Morning Routine,
  Pomodoro Focus, Quick Exercise), JSON import/export with fresh GUIDs and
  cleared completion state; `TrayIconService` — system tray integration.
- **ViewModels** (`ViewModels/`, CommunityToolkit.Mvvm): `PlayerViewModel`
  (DispatcherTimer step countdown, per-step + total progress, start/pause/
  resume/skip/back, `RoutineCompleted`/`StepCompleted` events),
  `LibraryViewModel`, `EditRoutineViewModel`, `HistoryViewModel`,
  `SettingsViewModel`.
- **Views** (`Views/`, WinUI 3): LibraryPage, PlayerPage, CompactPlayerPage
  (always-on-top transparent mini player), CompactLibraryPage,
  EditRoutinePage, HistoryPage, SettingsPage; `Styles/Styles.xaml`.
- **Packaging**: `GlassDo.iss` (Inno Setup), `build-installer.ps1`,
  unpackaged WinUI 3 (`WindowsPackageType=None`, self-contained WinAppSDK),
  x86/x64/ARM64 RIDs, app icon + logo.
- **CI**: `dotnet build` on windows-latest — green; Dependabot bumps for
  CommunityToolkit (8.2.2 → 8.4.2) and SDK BuildTools ran green; a
  WindowsAppSDK 1.6 → 2.7.2 bump failed the build and rolled back
  ([run 50292519695](https://github.com/Arvind826688/GlassDo/actions/runs/50292519695)).
- Community files: CONTRIBUTING, SECURITY, bug-report template, PR template,
  dependabot config, MIT LICENSE **absent** (roadmap §3).

### Known gaps (documented, not yet addressed)
- No test suite; CI is build-only.
- No LICENSE file (API `license: null`).
- JSON writes are not atomic (crash-mid-write risk — roadmap §8).

[1.0.0]: https://github.com/Arvind826688/GlassDo/releases/tag/v1.0.0
