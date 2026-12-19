# Spec — CI (spec-ci)

Continuous integration design and the plan.

## 1. Pipeline (`.github/workflows/ci.yml`)

```yaml
triggers:  push → main, pull_request → main
jobs:
  build (windows-latest)
    - checkout
    - setup-dotnet (8.x)
    - dotnet build
```

History: green since introduction; Dependabot bumps for CommunityToolkit and
SDK BuildTools ran green; the WindowsAppSDK 2.7.2 bump **failed** the build
and rolled back ([run 50292519695](https://github.com/Arvind826688/GlassDo/actions/runs/50292519695)) —
the gate doing its job.

## 2. Gates and why each exists

| Gate | Catches |
|---|---|
| `dotnet build` | compile breaks, XAML compile errors, WinAppSDK/CT API breaks |

## 3. What's missing (the honest list)

| Gap | Plan |
|---|---|
| No tests | roadmap §1 — models (recurrence logic, computed properties) + FileService round-trips are pure and CI-testable; needs an injectable data path (constructor param) |
| No lint gate | `dotnet format` candidate |
| No packaging build | `build-installer.ps1` is manual; a tag-triggered publish job is roadmap §4 companion |

## 4. Design decisions

- **windows-latest** — WinUI 3 requires Windows to build (WindowsAppSDK
  targets).
- **Build-only first** — WinUI UI tests need an interactive desktop; model/
  service tests are the CI-able subset, and they're where the logic lives
  (recurrence, duration, persistence).
- **No matrix** — one Windows runner; RID matrix is a publish concern, not a
  build concern.

## 5. Hygiene rules

1. Main stays green — the WindowsAppSDK 2.7.2 episode shows the gate works;
   failed bumps roll back automatically.
2. Docs-only pushes keep the build green.
3. Bump WindowsAppSDK deliberately ([roadmap.md](roadmap.md) §4).

## 6. Extending CI (roadmap-ordered)

| Candidate | Value | Cost |
|---|---|---|
| `dotnet test` job (models + FileService) | roadmap §1 | small (needs injectable path) |
| `dotnet format` gate | style parity | trivial |
| publish + Inno + release attach on tag | real artifacts | medium |
| ARM64 build arm | RID coverage | runner time |
