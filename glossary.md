# Glossary

Terms as used in this project's documentation.

## Framework & architecture

**WinUI 3** — Microsoft's native Windows UI framework (Windows App SDK);
GlassDo's UI layer.

**Windows App SDK (WinAppSDK)** — the runtime/SDK backing WinUI 3;
self-contained here (ships with the app).

**Unpackaged** — deployed as a plain EXE (`WindowsPackageType=None`) instead
of an MSIX/store package.

**Self-contained** — the WinAppSDK runtime is included in the publish output.

**MVVM** — Model-View-ViewModel; the app's layering (Views → ViewModels →
Models/Services).

**CommunityToolkit.Mvvm** — the MVVM library providing source generators.

**`[ObservableProperty]`** — source generator producing an observable
property from an attributed field.

**`[RelayCommand]`** — source generator producing an ICommand from a method.

**`DispatcherTimer`** — UI-thread timer driving the step countdown.

**Compact overlay** — the always-on-top transparent mini player/library.

## Domain

**Routine** — an ordered set of timed steps (Guid id, title, emoji icon,
recurrence).

**RoutineStep** — one timed unit (title + `DurationSeconds`).

**Auto-advance** — when a step's countdown hits zero, the next step loads
automatically.

**Recurrence** — `IsRecurring` + `RecurringDays` (DayOfWeek list) +
optional `ScheduledTime`.

**`IsDueToday`** — computed due state: non-recurring always due; otherwise
today must be scheduled AND not already completed today.

**`RecurringDisplay`** — human label: Daily / Weekdays / Weekends / day list.

**RoutineHistory** — a completion log entry (most-recent-first storage).

**Import/export** — JSON round-trip; imports get fresh GUIDs and cleared
completion state.

## Storage

**LocalAppData** — `%LOCALAPPDATA%\GlassDo\`; the only data location.

**Three-file store** — `routines.json`, `settings.json`, `history.json`.

**Silent fallback** — corrupt/missing files ⇒ defaults/empty (documented
trade-off).

**Default routines** — the three seeds created on first run.

**CamelCase + string enums** — the serializer options (with one export quirk
noted in [spec-errors.md](spec-errors.md) §6).

## Build

**WindowsAppSDKSelfContained** — csproj flag bundling the runtime.

**`WindowsPackageType=None`** — unpackaged deployment flag.

**Inno Setup** — installer script system (`GlassDo.iss`).

**`build-installer.ps1`** — publish + installer packaging helper.

**Dependabot rollback** — the WindowsAppSDK 2.7.2 bump that failed CI and was
reverted (the gate working).

**ADR** — architecture decision record ([decisions.md](decisions.md)).
