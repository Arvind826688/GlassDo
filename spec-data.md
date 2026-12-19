# Spec — Data (spec-data)

Models, persistence, and data lifecycle.

## 1. Models (`Models/`)

### Routine
```jsonc
{
  "id": "guid",                    // Guid.NewGuid at creation
  "title": "Morning Routine",
  "icon": "🌅",                     // emoji string
  "steps": [RoutineStep…],         // ordered
  "isRecurring": false,
  "recurringDays": [],             // DayOfWeek list (camelCase, string enums)
  "scheduledTime": "07:00:00",     // nullable TimeSpan
  "lastCompletedDate": "2026-12-19T00:00:00",  // nullable
  "createdAt": "…"
}
```
Computed (JSON-ignored): `TotalDuration` (Σ step durations),
`TotalDurationDisplay` (h:mm:ss if ≥1h else mm:ss), `StepCount`,
`IsDueToday`, `RecurringDisplay` (Daily / Weekdays / Weekends / comma day
list).

### RoutineStep
`title` + `durationSeconds` — the atomic unit the player counts down.

### RoutineHistory
Completion log entry (routine + timestamp context) — inserted
most-recent-first.

### AppSettings
Transparency, always-on-top, and app options (serialized camelCase).

## 2. Persistence (`Services/FileService.cs`)

| Aspect | Value |
|---|---|
| Location | `%LOCALAPPDATA%\GlassDo\` (created at construction) |
| Files | `routines.json`, `settings.json`, `history.json` |
| Serialization | System.Text.Json, camelCase, `JsonStringEnumConverter`, indented |
| Reads | async `ReadAllTextAsync` + deserialize; **missing file ⇒ defaults seeded** |
| Failure | catch-all ⇒ defaults/empty list (documented trade-off — [spec-errors.md](spec-errors.md) §3) |
| Writes | async `WriteAllTextAsync` (not atomic — crash-mid-write risk, roadmap §8) |

## 3. Import/Export contract

- `ExportRoutinesToJson` → indented camelCase JSON (no enum converter on
  export — `DayOfWeek` serializes as numbers in exports; noted as a quirk in
  [spec-errors.md](spec-errors.md) §6).
- `ImportRoutinesFromJson` → deserialize with the full options, then **assign
  fresh GUIDs** and **clear `LastCompletedDate`** — imported routines are new
  habits, not completed ones.
- Import errors ⇒ empty list (never partial garbage).
- File variants wrap the same logic with existence/catch guards.

## 4. First-run experience

No `routines.json` ⇒ three seeded routines:

| Routine | Icon | Steps |
|---|---|---|
| Morning Routine | 🌅 | Stretch 300s · Meditation 600s · Review Goals 180s |
| Pomodoro Focus | 🍅 | Deep Work 1500s · Short Break 300s |
| Quick Exercise | 💪 | Warm Up 120s · Push-ups 60s · Squats 60s · Plank 60s · Cool Down 120s |

## 5. Data lifecycle

```
first run ──▶ defaults seeded ──▶ edits persist on save
recurring ──▶ IsDueToday filters the library daily
complete ──▶ history entry (most-recent-first)
import   ──▶ fresh GUIDs, cleared completion
export   ──▶ portable JSON
```

No cloud, no sync, no telemetry — LocalAppData is the only store
([privacy-policy.md](privacy-policy.md) §3).

## 6. Backup / restore

Copy the three JSON files (app closed). Or use the built-in export for a
portable routines file. Erasure = delete the folder.
