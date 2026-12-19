# Decisions (Architecture Decision Records)

Significant decisions with lasting consequences, newest last. Format:
context → decision → consequences → status. Verified against the code before
recording.

---

## ADR-GD-1: WinUI 3 desktop app; unpackaged self-contained deployment

- **Status:** Accepted (initial design; reaffirmed 2026-12-19)
- **Context:** Options: MSIX/store packaging, unpackaged with shared runtime,
  unpackaged self-contained.
- **Decision:** Unpackaged EXE with `WindowsAppSDKSelfContained=true` — runs
  on Windows 10 1809+/11 without installs or store identity.
- **Consequences:** (+) Simplest distribution (copy/Inno); no store
  restrictions/telemetry; TrayIcon and overlay behaviors work unrestrained.
  (−) Larger output (runtime bundled); no auto-updates (manual); unpackaged
  WinUI has documented constraints ([research-log.md](research-log.md) R1).
- **Related:** [spec-delivery.md](spec-delivery.md) §3.

## ADR-GD-2: Tick-driven countdown with wall-clock history capture

- **Status:** Accepted (initial design)
- **Context:** `DispatcherTimer` ticks can drift/lag under system suspend;
  wall-clock countdowns can't pause cleanly.
- **Decision:** The visible countdown is tick-driven (pausable by design);
  `_startTime` wall-clock is captured for history accuracy.
- **Consequences:** (+) Pause/resume is exact; history reflects real elapsed
  time. (−) The displayed countdown can drift from wall clock across system
  suspend — documented trade-off; a wall-clock re-anchoring on resume is a
  candidate polish.

## ADR-GD-3: Silent fallback persistence (defaults on failure)

- **Status:** Accepted (initial design; trade-off documented)
- **Context:** Corrupt/partial JSON could block startup.
- **Decision:** FileService catches all read failures and returns defaults/
  empty; writes are plain async.
- **Consequences:** (+) The app always starts; first-run is seamless with
  seeded routines. (−) **Silent data loss** on corruption (a corrupt
  routines.json becomes the three seeds). Mitigations on the roadmap: atomic
  writes (§8) and export-as-backup UX. The trade-off is stated in
  [spec-errors.md](spec-errors.md) §3.
- **Related:** [spec-data.md](spec-data.md) §2.

## ADR-GD-4: Scheduled-routine reminders (PROPOSED)

- **Status:** Proposed (2026-12-19, documentation pass)
- **Context:** `IsDueToday` computes due state but nothing notifies the user;
  reminders would complete the recurrence feature.
- **Proposal:** Local toast notifications (WinUI/AppSDK) at the scheduled
  time for due routines, behind an opt-in setting. Local-only (no push, no
  cloud) — privacy-neutral ([privacy-policy.md](privacy-policy.md) §9).
- **Consequences:** (+) The scheduling feature becomes actionable. (−) New
  notification permission surface; background-trigger plumbing (AppSDK
  background task) is real work.
- **Decision needed from:** repo owner. No action taken in this docs pass.

## ADR-GD-5: Start tagging releases (PROPOSED)

- **Status:** Proposed (2026-12-19, documentation pass)
- **Context:** No tags/releases; [changelog.md](changelog.md) compare links
  don't resolve.
- **Proposal:** Tag `v1.0.0`, publish a GitHub release with the installer
  attached (built by `build-installer.ps1`), tag future versions per the
  checklist.
- **Consequences:** (+) Addressable versions; installer distribution without
  committing binaries. (−) None of substance.
- **Decision needed from:** repo owner. No action taken in this docs pass.

## ADR-GD-6: English-only, no resource infrastructure

- **Status:** Accepted (2026-12-19, documentation pass)
- **Context:** WinUI's resource system (`Resources.resw` + `x:Uid`) exists;
  the app's strings are few.
- **Decision:** English-only; contributor rules keep retrofit mechanical
  ([spec-i18n.md](spec-i18n.md) §4).
- **Consequences:** (+) No resource plumbing. (−) Localization later is a
  MINOR release.
- **Related:** the `RecurringDisplay` day-name quirk documented in
  [spec-i18n.md](spec-i18n.md) §3.

## ADR-GD-7: CommunityToolkit.Mvvm source generators as the MVVM mechanism

- **Status:** Accepted (initial design)
- **Context:** Alternatives: hand-written INotifyPropertyChanged, Fody
  weaving, other MVVM frameworks.
- **Decision:** `CommunityToolkit.Mvvm` with `[ObservableProperty]`/
  `[RelayCommand]` source generators.
- **Consequences:** (+) Minimal boilerplate; compile-time generation
  (debuggable); Microsoft-maintained. (−) Generator dependency; generated-
  code debugging indirection — standard and accepted.
- **Related:** [research-log.md](research-log.md) R2.
