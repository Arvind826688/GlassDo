# Roadmap

Future work for **GlassDo**, strictly within the declared scope: a transparent
routine timer and focus overlay for Windows. Items close gaps within that
scope; cloud sync, notifications-as-product, and cross-platform are plan
revisions.

Legend: 🔎 researched (see [research-log.md](research-log.md)) · 🧪 test strategy known · 📄 spec exists

## Next (v1.1.0) — verification & hygiene

### 1. Test suite for models + FileService 🧪
Pure, CI-testable without a UI:
- `Routine.TotalDuration/TotalDurationDisplay` (hours vs. minutes format),
  `IsDueToday` (recurring day match, completed-today suppression, non-
  recurring always-due), `RecurringDisplay` (Daily/Weekdays/Weekends/list).
- `FileService` round-trips (routines/settings/history), default seeding,
  import/export (fresh GUIDs, cleared completion), corrupt-file fallbacks
  (needs an injectable data path — see §3).
- xUnit + `dotnet test` in the existing CI job.

### 2. CI upgrade 🧪
Current gate is `dotnet build` only. Add the `dotnet test` job; keep the
build matrix (x64) and add a `windows-2022` arm if the WinAppSDK churn
continues.

### 3. LICENSE + repo hygiene 📄
No LICENSE file (`license: null`). Add MIT (org pattern) — the ToS currently
states the default-copyright consequence. Also: the ~131 KB `GlassDo.png`
logo in-repo is fine; the installer artifacts story is a decision
([commits.md](commits.md) §5).

### 4. WindowsAppSDK bump policy 🧪
The 2.7.2 Dependabot bump failed CI and rolled back. Policy: bump WinAppSDK
only across tested majors, and pin the SDK runtime line in the changelog
when adopted ([spec-delivery.md](spec-delivery.md) §6).

## Later (v1.2.0) — routine quality

### 5. Scheduled-routine reminders (ADR-GD-4, proposed) 📄
`IsDueToday` already computes due state; add a tray toast when a scheduled
routine becomes due (WinUI toast notifications). Opt-in setting.

### 6. Routine editing UX 📄
Drag-to-reorder steps, step templates (duplicate an existing routine),
duplicate-and-modify.

### 7. History analytics 📄
Completion streaks and per-routine completion counts (data already
persisted) — presentation-only additions.

### 8. Data safety 🧪
Atomic writes (tmp + rename) for the three JSON files — the current
`WriteAllTextAsync` can truncate on crash mid-write.

## Explicitly out of scope (do not add without a plan revision)

Cloud sync/accounts · push notifications as a product · audio/voice guidance ·
cross-platform (WinUI is Windows) · charts/trend analytics · multi-user.

## Release checklist (every version)

1. CI green (build + tests once §1 lands) — [spec-ci.md](spec-ci.md)
2. [changelog.md](changelog.md) updated (Keep a Changelog)
3. Version bumped in `GlassDo.csproj` + `GlassDo.iss` kept in sync
4. [commits.md](commits.md) convention respected; docs cross-links intact
