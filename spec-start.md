# Spec — Getting Started (spec-start)

Zero to a running routine, then zero to contributing.

## 1. Prerequisites

| Requirement | Version | Notes |
|---|---|---|
| Windows | 10 1809+ / 11 | `TargetPlatformMinVersion 10.0.17763.0` |
| .NET SDK | 8.0.x | `net8.0-windows10.0.22621.0` |
| Windows App SDK | 1.6 | self-contained (`WindowsAppSDKSelfContained=true`) — no separate runtime install |
| Workload | Windows App SDK C# templates not required | plain `dotnet build` works |

## 2. Build & run

```powershell
git clone https://github.com/Arvind826688/GlassDo.git
cd GlassDo
dotnet build GlassDo.csproj -c Release
dotnet run --project GlassDo.csproj
```

The Library page opens with three seeded routines (Morning Routine,
Pomodoro Focus, Quick Exercise).

## 3. First routine (3 minutes)

1. **Library** → pick a seeded routine (or Edit to make your own): title,
   emoji icon, steps with durations.
2. **Play** → the step countdown starts; the per-step and total progress bars
   advance; steps auto-advance when time expires.
3. Controls: pause/resume, skip forward, step back.
4. On completion, a history entry is written.
5. Toggle **Compact** mode → the always-on-top transparent mini player floats
   over your work.
6. **Settings** → transparency and always-on-top options.

## 4. Data locations

| File | Purpose |
|---|---|
| `%LOCALAPPDATA%\GlassDo\routines.json` | your routines |
| `%LOCALAPPDATA%\GlassDo\settings.json` | app settings |
| `%LOCALAPPDATA%\GlassDo\history.json` | completion log |

Export/Import (JSON) lives in the Library flow — imported routines get fresh
GUIDs and cleared completion state.

## 5. Build & CI parity

```powershell
dotnet build GlassDo.csproj -c Release
```

CI runs exactly this on windows-latest ([spec-ci.md](spec-ci.md)). No test
suite yet — the model/service tests are roadmap §1 (pure logic, no UI needed).

## 6. Troubleshooting

| Symptom | Cause | Fix |
|---|---|---|
| `MSB4801`/WinAppSDK errors at build | wrong SDK or missing workload | install .NET 8 SDK; let the self-contained WinAppSDK restore |
| Build fails after a Dependabot bump | WindowsAppSDK major jump (2.7.2 did this) | roll back the pin; bump deliberately ([roadmap.md](roadmap.md) §4) |
| Routines/settings lost | `LocalAppData\GlassDo` cleared, or corrupt JSON (falls back to defaults — documented) | restore from an export file |
| Timer pauses when minimized | normal timer behavior on some power plans | keep the app running; compact mode is the designed usage |
| Tray icon missing | Explorer restart | TrayIconService re-registers on app start |

## 7. Contributor quick-path

1. Read [plan.md](plan.md) §2 (WinUI-only; local-only; no reminders-as-
   product) and [decisions.md](decisions.md).
2. `dotnet build` green before/after; roadmap §1's tests are the first CI
   upgrade.
3. Follow [commits.md](commits.md); model/service changes need tests in the
   same change once §1 lands.
4. Architecture proposals (reminders, sync) are plan revisions — ADR first
   ([decisions.md](decisions.md) ADR-GD-4).
