# Privacy Policy

**Effective date:** 2026-12-19 · **Project:** GlassDo · **Maintainer:**
Arvind826688 (UnnatSystems)

## 1. Scope

This policy covers the GlassDo **software** (source, installer, docs) and its
**repository** on GitHub. The software is a local desktop app — everything
stays on your machine.

## 2. The short version

GlassDo has **no network code at all**. Your routines, settings, and history
live in three JSON files under `%LOCALAPPDATA%\GlassDo\` on your machine.
There are **no accounts, no telemetry, no analytics, no crash reporting, no
ads, and no cloud sync** — nothing leaves your machine, ever.

## 3. Data the software processes (all local)

| Data | Where | Lifetime |
|---|---|---|
| Routines you create (titles, emoji icons, steps, durations, schedules) | `%LOCALAPPDATA%\GlassDo\routines.json` | until you delete them or the file |
| Settings (transparency, always-on-top, options) | `settings.json` | same |
| Completion history | `history.json` | same |
| Nothing else | — | — |

**Note on content sensitivity:** routines can reveal habits/schedules
(when you meditate, when you work). They're stored under your user profile's
ACL with no exfiltration path — the only exposure is someone with access to
your machine account.

## 4. What the software does NOT do

- No network connections of any kind (verified: no networking APIs in the
  codebase).
- No background services, autostart entries, or scheduled tasks.
- No registry writes.
- No reading of files outside its own data directory.

## 5. Installer & portable

- **Installer** (`GlassDo.iss` via `build-installer.ps1`): Inno Setup —
  program files, start-menu entry, standard uninstall entries. The self-
  contained WinAppSDK payload ships with the app.
- Unpackaged by design (`WindowsPackageType=None`) — no MSIX/store identity,
  no store telemetry.

## 6. Data the project's infrastructure processes (GitHub)

Repository interactions are governed by [GitHub's Privacy Statement](https://docs.github.com/en/site-policy/privacy-policies/github-privacy-statement).
The CI pipeline builds public source on Windows runners — no user data exists
in the repository, no secrets are used. **Please don't attach real routine
data reflecting personal schedules to issues** — synthetic examples only.

## 7. Your rights

- **App data:** you are the controller and processor — inspect (open the
  JSON), export (built-in JSON export), rectify (edit in-app), erase (delete
  routines or the `GlassDo` folder).
- **Repository data:** for personal data in commits/issues you authored,
  open an issue and the maintainer will assist via GitHub's processes.
- The project performs no processing of personal data on behalf of its users
  ([research-log.md](research-log.md) R4 records the OSS-GDPR analysis).

## 8. Children

General-audience desktop utility; no personal data is collected from anyone
by the project itself.

## 9. Changes

Material changes land as commits to this file with a new effective date and
a [changelog.md](changelog.md) note. Any feature adding network, sync,
accounts, or reminders with external delivery (reminders are proposed —
ADR-GD-4 — and are local toasts, not cloud) requires a plan revision, an
ADR, and a fresh review of this policy first.

## 10. Contact

Open an issue at https://github.com/Arvind826688/GlassDo/issues.
