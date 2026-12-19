# Spec — Engine (spec-engine)

The player/timer engine and the recurrence logic — the two pieces of actual
business logic in the app.

## 1. Player engine (`ViewModels/PlayerViewModel.cs`)

### State machine

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Running: Start()
    Running --> Paused: Pause()
    Paused --> Running: Resume()
    Running --> Running: tick (1s) — decrement, update progress
    Running --> NextStep: remaining == 0 (auto-advance)
    NextStep --> Running: LoadStep(next)
    NextStep --> Completed: last step
    Completed --> [*]: RoutineCompleted event
    Running --> [*]: BackRequested (exit)
```

### Mechanics
- `DispatcherTimer` ticks (UI-thread); `_remainingSeconds` decrements; the
  step auto-advances at zero.
- `LoadRoutine` resets indices/counters, captures `_startTime`, loads step 0.
- `LoadStep` sets `CurrentStep`, resets remaining, updates `StepNumber`,
  `StepProgressText` ("Step i of N"), resets `ProgressValue`.
- `UpdateTimeDisplay`: `h:mm:ss` when ≥1 hour else `mm:ss` (matches
  `Routine.TotalDurationDisplay`).
- Two progress bars: `ProgressValue` (within step) and `TotalProgressValue`
  (across steps incl. completed ones).
- Events out: `RoutineCompleted`, `StepCompleted`, `BackRequested` — the View
  listens (navigation/history writes stay in the View layer per MVVM).
- `_startTime` + `_stepsCompleted` track wall-clock context for the history
  entry.

## 2. Recurrence logic (`Models/Routine.cs`)

`IsDueToday`:
1. Non-recurring ⇒ always due.
2. `RecurringDays` non-empty and today ∉ list ⇒ not due.
3. `LastCompletedDate?.Date == today` ⇒ not due (already done).
4. Otherwise due.

`RecurringDisplay`:
| Days | Label |
|---|---|
| empty or 7 | "Daily" |
| Mon–Fri exactly | "Weekdays" |
| Sat+Sun exactly | "Weekends" |
| other | comma-joined 3-letter day names |

These are pure properties — the first test targets ([roadmap.md](roadmap.md) §1).

## 3. DispatcherTimer caveat (documented)

`DispatcherTimer` ticks on the UI thread and can lag while the process is
idle/suspended (power throttling). `_startTime` (wall clock) is captured so
history remains accurate even if ticks drift; the countdown itself is
tick-driven by design (pausable) — a wall-clock-driven countdown would break
pause/resume semantics. Documented as the design trade-off
([decisions.md](decisions.md) ADR-GD-2).

## 4. MVVM structure

| Layer | Content |
|---|---|
| Views | XAML pages (Library/Player/Compact×2/Edit/History/Settings) + code-behind for navigation only |
| ViewModels | `ObservableObject` base; `[ObservableProperty]` source-generated properties; `[RelayCommand]` methods |
| Services | `FileService` (persistence), `TrayIconService` (system tray) |

Source generators (`CommunityToolkit.Mvvm`) eliminate INotifyPropertyChanged
boilerplate — the researched standard for WinUI 3 MVVM
([research-log.md](research-log.md) R1).

## 5. Extension seams

- New step behaviors (pause-able steps, per-step sound) extend
  `PlayerViewModel`'s tick handler.
- Reminders (ADR-GD-4) hook `IsDueToday` at app start + tray toast.
- Analytics (roadmap §7) read `RoutineHistory` directly.

## 6. Complexity

| Path | Cost |
|---|---|
| tick | O(1) |
| `evaluateRoutine`-equivalent (IsDueToday) | O(days list) |
| history add | O(file) rewrite (small files) |
