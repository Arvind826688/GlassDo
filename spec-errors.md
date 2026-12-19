# Spec — Errors (spec-errors)

Error-handling model: persistence guards, player lifecycle, and packaging.

## 1. Error taxonomy

| Layer | Kind | Mechanism |
|---|---|---|
| Persistence | file missing | defaults seeded (routines) / fresh instances (settings, history) |
| Persistence | corrupt JSON | catch-all → defaults/empty (documented trade-off) |
| Persistence | write I/O failure | exception propagates to caller (SaveRoutines/Settings/History are fire-and-forget from VMs — surfacing to UI is a gap, [spec-errors] §6) |
| Persistence | import bad JSON | empty list returned (never partial garbage) |
| Import | duplicate/old GUIDs | fresh GUIDs assigned + completion cleared by design |
| Player | routine with zero steps | LoadRoutine guards (`Count > 0`); no crash |
| Player | index out of range | LoadStep guards |
| App | WinUI unhandled exception | framework dialog (no global handler shipped) |
| Packaging | WindowsAppSDK major bump breaking build | Dependabot gate caught it; rolled back ([changelog.md](changelog.md)) |

## 2. Import/export error contract

| Case | Result |
|---|---|
| Invalid JSON string | `ImportRoutinesFromJson` → empty list |
| Missing file | `ImportRoutinesFromFileAsync` → empty list |
| Valid JSON, wrong shape | empty list |
| Valid list | fresh GUIDs + `LastCompletedDate = null` (imports are new habits) |

## 3. The silent-fallback trade-off

`FileService` catches **everything** and returns defaults. Consequences:

- (+) The app always starts; corrupt data never blocks usage; first-run is
  seamless (defaults seeded).
- (−) Data loss is silent: a corrupted `routines.json` becomes the three
  default routines on next launch with no warning. Documented as the accepted
  trade-off ([decisions.md](decisions.md) ADR-GD-3); the atomic-write item
  (roadmap §8) reduces the cause, and a "backup before overwrite" step is the
  candidate cure.

## 4. Failure artifacts

| Crash point | Left on disk |
|---|---|
| during `WriteAllTextAsync` | possibly truncated file → next load falls back to defaults |
| during history insert | same pattern |

This is why roadmap §8 (atomic writes) exists.

## 5. Player lifecycle errors

| Case | Handling |
|---|---|
| Zero-step routine loaded | guard: no step loads; player idle (Start on empty does nothing harmful) |
| Skip on last step | index guard → completes |
| Back on first step | index guard → stays |
| Double Start | timer restarts current step (idempotent-enough; documented) |

## 6. Known gaps (documented, roadmap)

| Gap | Path |
|---|---|
| Save failures are silent (no UI toast) | UI surfacing candidate |
| Non-atomic JSON writes | roadmap §8 |
| No global exception handler/log | candidate (file log) |
| Export drops the enum converter (DayOfWeek as numbers) | documented quirk ([spec-i18n.md](spec-i18n.md) §3); aligning export/import options is a small fix |

## 7. Message change policy

UI strings are WinUI XAML-resident; the FileService fallback behavior (not
strings) is the tested contract. Changes to fallback semantics must update
the roadmap §1 tests in the same commit ([commits.md](commits.md) §4).
