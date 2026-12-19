# Commits — Convention & History

Commit conventions plus the development history grounding
[changelog.md](changelog.md).

## 1. Convention

Conventional Commits style: `type: imperative summary` (lowercase, no
trailing period, ≤72 chars). Types: `feat`, `fix`, `test`, `ci`, `docs`,
`chore`, `build`. Dependabot bumps use its own style and are recorded as-is.

## 2. Remote-first workflow note

Changes land via the GitHub Contents API (file-by-file commits); each push
triggers the build gate. The gate is the **final commit of a batch**.

## 3. Verified history

### v1.0.0 — initial implementation (2026-12-18)
Models (Routine with recurrence, Step, History, AppSettings), FileService
(3-file JSON store, defaults, import/export), TrayIconService, 5 ViewModels,
8 WinUI views, styles, packaging (Inno Setup + build-installer.ps1),
app icon/logo. No tests.

### CI & dependency maintenance (2026-12-18 →)
| Commit | Message | Evidence |
|---|---|---|
| (batch) | ci: add dotnet build workflow | CI green from introduction |
| (Dependabot) | Bump CommunityToolkit.Mvvm from 8.2.2 to 8.4.2 | **success** |
| (Dependabot) | Bump Microsoft.Windows.SDK.BuildTools to 10.0.28000.3231 | **success** |
| (Dependabot) | Bump Microsoft.WindowsAppSDK from 1.6.240923002 to 2.7.2 | **run [50292519695](https://github.com/Arvind826688/GlassDo/actions/runs/50292519695): failure — rolled back** (the gate working) |
| (Dependabot graph) | nuget in /. - Update #1801121387 | **success** |

### Documentation restoration (2026-12-19)
`docs:` batch adding the 22-file documentation system with README
cross-links. Gate: `dotnet build` must stay green after the push (no code
touched).

## 4. Lessons encoded

1. **The build gate catches bad dependency majors** — the WindowsAppSDK 2.7.2
   episode is the gate working exactly as designed; failed bumps roll back
   without maintainer archaeology.
2. **MVVM keeps logic testable** — the recurrence and duration logic lives in
   Models (pure), not code-behind; the roadmap's first tests need no UI.
3. **Silent fallbacks need documentation** — the FileService catch-all is a
   real data-loss trade-off; recorded in [spec-errors.md](spec-errors.md) §3
   with the atomic-write mitigation on the roadmap.
4. **Self-contained unpackaged WinUI is a real deployment strategy** — the
   csproj flags make the app runnable without store/runtime installs
   ([research-log.md](research-log.md) R1).

## 5. Pending maintainer decisions (recorded, not acted on)

- LICENSE selection — roadmap §3.
- Reminders adoption — ADR-GD-4.
- Release tagging — ADR-GD-5.
- WindowsAppSDK bump policy — roadmap §4.

## 6. Documentation commits

Docs land as `docs:` commits. Docs-only batches must not touch `*.cs`,
`*.xaml`, or `GlassDo.csproj` — the `dotnet build` CI is the no-regression
guard on every docs push ([spec-ci.md](spec-ci.md)).
