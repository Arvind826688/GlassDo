# Spec — Visual (spec-visual)

Presentation standards: UI, docs diagrams, naming.

## 1. UI visual contract

| Element | Spec |
|---|---|
| Framework | WinUI 3 (Fluent design defaults) |
| Transparency | adjustable on the compact overlay (`AppSettings`) |
| Always-on-top | compact player opt-in |
| Icon | emoji per routine (`🌅`, `🍅`, `💪` seeds) |
| Brand | GlassDo.png logo, GlassDo.ico app icon |
| Theme | Fluent default (light/dark follows OS) |

## 2. Timer presentation contract

| State | Display |
|---|---|
| ≥1 hour remaining | `h:mm:ss` |
| <1 hour | `mm:ss` |
| Progress | per-step bar + total bar (both 0–1 doubles) |
| Step counter | "Step i of N" text |

Explicit custom format strings (no locale drift) — [spec-i18n.md](spec-i18n.md) §2.

## 3. Documentation diagrams

- `flowchart TD` for the MVVM layering (Views → VMs → Models/Services) — the
  README's original, kept accurate.
- Tables over prose for models, files, routes/knobs.

## 4. Naming conventions

| Kind | Convention | Examples |
|---|---|---|
| Views | PascalCase + Page | `LibraryPage.xaml`, `CompactPlayerPage.xaml` |
| ViewModels | PascalCase + ViewModel | `PlayerViewModel.cs`, `SettingsViewModel.cs` |
| Models | PascalCase singular | `Routine.cs`, `RoutineStep.cs` |
| Services | PascalCase + Service | `FileService.cs`, `TrayIconService.cs` |
| JSON fields | camelCase | `isRecurring`, `lastCompletedDate` |
| Docs files | kebab-case | `spec-engine.md`, `play-listing.md` |

## 5. Numbers & presentation

- Durations: integer seconds internally; display via the explicit formats.
- Step indices: 1-based in UI text, 0-based internally.
- Progress values: doubles 0–1 (bind to WinUI progress controls).

## 6. Badges (README header)

| Badge | Source |
|---|---|
| CI workflow | GitHub Actions badge (branch=main) |
| .NET | static `8` shield |
| License | TODO shield until LICENSE lands ([roadmap.md](roadmap.md) §3) |

## 7. Documentation voice

- Present tense, direct ("The player advances…").
- MVVM layering always named when describing behavior (View/VM/Service).
- Statuses exactly: **Implemented (traced)**, **Implemented (CI-verified)**,
  **Planned**, **Proposed**, **Out of scope** ([plan.md](plan.md) §3).
