# Research Log

Sources consulted and findings applied during the documentation restoration
(2026-12-19). Format: what was researched → what was learned → where it
landed.

## R1 — WinUI 3 unpackaged deployment (authoritative)

**Sources:**
- [Microsoft Learn – Distribute an unpackaged WinUI 3 app](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/unpackage-winui-app)
- [Microsoft Learn – WinUI 3](https://learn.microsoft.com/en-us/windows/apps/winui/winui3/)

**Findings applied:**
- `WindowsPackageType=None` + `WindowsAppSDKSelfContained=true` is the
  documented self-contained unpackaged shape — exactly this csproj; the docs
  describe the deployment consequence (no store/MSIX, larger output, no
  client prerequisites) ([spec-delivery.md](spec-delivery.md) §3).
- Single-file EXE publish is supported on WinAppSDK 1.5+ — noted as a
  candidate simplification (researched, not required).
- The 1809 platform minimum in the csproj is the authoritative Windows-10
  floor — README updated to state it.

## R2 — CommunityToolkit.Mvvm source generators

**Sources:**
- [Microsoft Learn – ObservableProperty attribute](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/observableproperty)
- [Julian's Blog – Intro to MVVM Source Generators](https://blog.ewers-peters.de/introduction-to-mvvm-source-generators-for-dotnet)

**Findings applied:**
- `[ObservableProperty]` on fields generates observable properties;
  `[RelayCommand]` generates commands — the codebase's idiom throughout the
  ViewModels; documented as the MVVM mechanism ([spec-engine.md](spec-engine.md)
  §4) and the reason the ViewModels are small.

## R3 — WindowsAppSDK major-bump risk (verified in this repo's CI)

**Sources:**
- This repository's run history: `Bump Microsoft.WindowsAppSDK from
  1.6.240923002 to 2.7.2` — **run 50292519695 failed** (the gate worked);
  CommunityToolkit 8.4.2 and SDK BuildTools bumps ran green.

**Findings applied:**
- WinAppSDK majors are the risky dependency here; the bump policy (deliberate
  majors, tested) is roadmap §4 and the episode is recorded in
  [changelog.md](changelog.md).

## R4 — OSS/GDPR framing for a zero-network desktop app

**Sources:**
- [TermsFeed – Will GDPR affect open-source projects?](https://www.termsfeed.com/blog/gdpr-open-source/)
- [GDPR.eu – privacy notice guidelines](https://gdpr.eu/privacy-notice/)

**Findings applied:**
- Zero-network + local-only storage gives users full
  controller/processor status; the policy leads with that and documents the
  exact files ([privacy-policy.md](privacy-policy.md) §2–3).

## R5 — Repo-state facts (verified, not assumed)

**Sources:**
- The repository API: tree (44 files), metadata (`license: null`, default
  `main`), run history.

**Findings applied:**
- No LICENSE (`license: null`) — roadmap §3; README/ToS state the default-
  copyright consequence.
- The WindowsAppSDK 2.7.2 failure is the only red run — the build gate's
  efficacy demonstrated ([spec-ci.md](spec-ci.md) §1).
- The MVVM structure is real (5 ViewModels, 8 views, 2 services) — the
  architecture docs describe the actual layout, not an aspiration.

## Accuracy checks performed during restoration

- Verified `IsDueToday`'s three-step logic and `RecurringDisplay`'s
  Daily/Weekdays/Weekends mapping against `Routine.cs` before documenting.
- Verified `ImportRoutinesFromJson`'s GUID-reset + completion-clear behavior
  from `FileService` before writing the import contract.
- Verified the self-contained/unpackaged csproj flags before describing the
  deployment model.
- Verified the WindowsAppSDK 2.7.2 CI failure from run history rather than
  assuming.

## Open questions raised (tracked, not decided)

1. LICENSE selection (MIT suggested to match the org) — roadmap §3.
2. Reminders adoption (ADR-GD-4) — local toasts vs. none.
3. Atomic writes for the three JSON files — roadmap §8.
