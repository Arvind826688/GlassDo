# GlassDo — Project Plan

**GlassDo** — a transparent routine timer and focus overlay application for
Windows built with WinUI 3 and .NET 8.

> Status: **Implemented & build-verified** — CI runs `dotnet build` (green;
> one WindowsAppSDK 2.7.2 Dependabot bump failed and was rolled back). No test
> suite yet — docs distinguish traced-in-source from CI-proven
> ([plan.md](plan.md) §3).

---

## 1. Objectives

1. **Guided routines with auto-advance**: multi-step timed routines (morning
   ritual, pomodoro, workout) that step forward automatically — a focus tool,
   not a stopwatch collection.
2. **Stay-on-screen**: a compact, transparent, always-on-top mini player so
   the routine runs beside whatever you're doing.
3. **Habit tracking**: recurring schedules (daily/weekdays/weekends/specific
   days) with completion history and JSON import/export.

## 2. Scope

### In scope
- **Library** (LibraryPage/CompactLibraryPage): routine list with icons,
  durations, recurrence labels.
- **Player** (PlayerPage/CompactPlayerPage): step timer with progress bars
  (per-step + total), auto-advance, pause/resume, skip, back, step counter.
- **Editor** (EditRoutinePage): create/edit routines (title, icon, steps with
  durations), recurrence scheduling.
- **History** (HistoryPage): completion log via `RoutineHistory`.
- **Settings** (SettingsPage): transparency, always-on-top, and app options.
- **Persistence**: 3 JSON files in `LocalApplicationData\GlassDo`
  (routines/settings/history) + JSON import/export.
- **Packaging**: Inno Setup (`GlassDo.iss`) + `build-installer.ps1`; unpackaged
  WinUI 3 (self-contained Windows App SDK).

### Out of scope (explicitly)
- **Cloud sync / accounts** — local JSON only.
- **Notifications/reminders for scheduled routines** — scheduling filters the
  library (`IsDueToday`); push reminders are a plan revision.
- **Audio/voice guidance mid-routine.**
- **Cross-platform** — WinUI 3 is Windows-only by design.
- **Statistics beyond completion history** (no charts/trends).

## 3. Functional requirements (as implemented)

| # | Requirement | Status | Verified by |
|---|---|---|---|
| FR-1 | Routine model: Guid id, title, icon, ordered steps | Implemented (traced) | `Models/Routine.cs` |
| FR-2 | Total duration computed from steps; HH:MM:SS/MM:SS display | Implemented (traced) | `Routine.TotalDuration(Display)` |
| FR-3 | Recurring schedules: days list, `IsDueToday` (day check + completed-today check), display text (Daily/Weekdays/Weekends/list) | Implemented (traced) | `Routine.IsDueToday`, `RecurringDisplay` |
| FR-4 | RoutineStep with `DurationSeconds` | Implemented (traced) | `Models/RoutineStep.cs` |
| FR-5 | History entries persisted, most-recent-first | Implemented (traced) | `FileService.AddHistoryEntryAsync` |
| FR-6 | JSON persistence for routines/settings/history in LocalAppData | Implemented (traced) | `FileService` |
| FR-7 | Default routines seeded on first run (Morning/Pomodoro/Exercise) | Implemented (traced) | `FileService.GetDefaultRoutines` |
| FR-8 | JSON import/export with fresh GUIDs + cleared completion state | Implemented (traced) | `FileService.Import/Export*` |
| FR-9 | Player engine: load routine → per-step countdown → auto-advance → RoutineCompleted event | Implemented (traced) | `PlayerViewModel` |
| FR-10 | Player controls: start/pause/resume/skip/back | Implemented (traced) | `PlayerViewModel` RelayCommand set |
| FR-11 | Compact always-on-top overlay mode | Implemented (traced) | `CompactPlayerPage`, `CompactLibraryPage` |
| FR-12 | System tray integration | Implemented (traced) | `Services/TrayIconService.cs` |
| FR-13 | MVVM throughout (CommunityToolkit.Mvvm ObservableProperty/RelayCommand) | Implemented (traced) | all ViewModels |

## 4. Non-functional requirements

| # | Requirement | Approach |
|---|---|---|
| NFR-1 | Modern stack | WinUI 3 (WindowsAppSDK 1.6), .NET 8, C# 12, MVVM source generators |
| NFR-2 | Unpackaged deployment | `WindowsPackageType=None` + self-contained WinAppSDK — no MSIX store needed |
| NFR-3 | Architectures | x86/x64/ARM64 RIDs declared |
| NFR-4 | Degrade gracefully | FileService catches and falls back (defaults/empty) |
| NFR-5 | Build-verified CI | `dotnet build` |

## 5. Architecture at a glance

```mermaid
flowchart TD
    Views["WinUI 3 Views (Library, Player, CompactPlayer, EditRoutine, History, Settings)"] --> VMs["CommunityToolkit.Mvvm ViewModels"]
    VMs --> Models["Models (Routine, RoutineStep, RoutineHistory, AppSettings)"]
    VMs --> Services["Services (FileService, TrayIconService)"]
```

Details: [spec-engine.md](spec-engine.md) (player engine), [spec-backend.md](spec-backend.md)
(components & services), [spec-data.md](spec-data.md) (persistence).

## 6. Milestones

| Milestone | Status |
|---|---|
| M1 — Models (Routine/Step/History/AppSettings) with recurrence logic | Implemented (traced) |
| M2 — FileService (3-file JSON, defaults, import/export) | Implemented (traced) |
| M3 — Player engine (timer, auto-advance, controls) | Implemented (traced) |
| M4 — Views: Library/Player/Compact/Edit/History/Settings + tray | Implemented (traced) |
| M5 — Packaging (Inno Setup, build-installer.ps1) + CI build gate | Implemented (CI-verified for build) |
| M6 — Test suite (models + FileService round-trips) | **Planned** — [roadmap.md](roadmap.md) §1 |
| M7 — LICENSE + CI matrix | **Planned** — [roadmap.md](roadmap.md) §3 |
| M8 — Scheduled-routine reminders | Proposed — [decisions.md](decisions.md) ADR-GD-4 |

## 7. Risks & mitigations

| Risk | Mitigation |
|---|---|
| WindowsAppSDK major bumps break build (the 2.7.2 failure) | Dependabot bumps run the build gate; failed bumps roll back automatically — tracked in [changelog.md](changelog.md) |
| CI build-only: runtime UI paths untested | roadmap §1 targets models/services (pure); UI-test story documented as out of CI scope ([spec-ci.md](spec-ci.md) §4) |
| No LICENSE | roadmap §3 — the ToS states the default-copyright consequence honestly |
| File corruption | FileService catch-all falls back to defaults/empty (documented trade-off — [spec-errors.md](spec-errors.md) §3) |
| DispatcherTimer drift | player uses wall-clock start time alongside ticks (traced in `PlayerViewModel`) |
