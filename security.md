# Security (security.md)

Threat model for GlassDo — a **local desktop routine timer** with no
network, no accounts, and JSON persistence in the user's AppData. The attack
surface is minimal; the analysis focuses on data handling and the one
subprocess-adjacent surface (packaging scripts).

## 1. Security stance (plain statement)

GlassDo reads/writes only its own three JSON files in the user's
`LocalApplicationData`, shows UI, and integrates the system tray. There is
**no network code, no elevation, no dynamic code loading, and no process
spawning** at runtime. Its data (routines) is user-created and non-sensitive
by nature.

## 2. Threat model (STRIDE-lite)

| Threat | Vector | Status |
|---|---|---|
| Spoofing | n/a (no auth/identity/network) | n/a |
| Tampering | hand-edited JSON routines (e.g. huge step counts) | **Bounded** — values feed timers/lists; pathological sizes degrade UI, not security |
| Repudiation | no logs | **Accepted** (local utility) |
| Information disclosure | routines.json reveals the user's habits/schedule | **Accepted by design** — stored in the user's own AppData under their ACL; no exfiltration path exists |
| DoS | corrupt/huge JSON | **Bounded** — catch-all falls back to defaults; huge lists degrade UI only |
| Elevation of privilege | manifest | **Mitigated** — `app.manifest` with no elevation request; unpackaged app runs at user privilege |

## 3. Implemented controls (traced in source)

| Control | Where |
|---|---|
| No network APIs anywhere | codebase audit surface: 15 C# files, zero `HttpClient`/sockets |
| No dynamic code execution | no `eval`-equivalents, no assembly loading |
| Failure containment | FileService catch-alls; player index guards |
| Import sanitization | fresh GUIDs + cleared completion state on import (no id collision hijacking) |
| Data at rest under user ACL | `%LOCALAPPDATA%\GlassDo\` inherits the user's profile ACLs |

## 4. The import surface (the one interesting vector)

Imported JSON becomes `Routine` objects. Worst cases from malicious files:

| Malicious field | Impact | Bound |
|---|---|---|
| Huge `steps` list (millions) | UI memory/render load | practical limits; import accepts it — a count cap is a candidate (roadmap polish) |
| Giant strings (title/step) | UI rendering load | same |
| Wrong types | deserialization fails → empty list (caught) | safe |

No file writes outside the app's own data dir; no code execution paths. The
import is data-shaped, not executable — the design holds.

## 5. Packaging/pipeline notes

- `build-installer.ps1` and `GlassDo.iss` run **only on the maintainer's
  machine** when producing installers — they are not part of the app runtime.
- Self-contained WinAppSDK output is large but inert; no auto-update mechanism
  exists (updates = manual download) — no update-channel attack surface.

## 6. Supply chain

Three NuGet dependencies (CommunityToolkit.Mvvm, WindowsAppSDK, SDK
BuildTools) — Microsoft/Community-maintained; Dependabot active; CI gates
bumps (the WinAppSDK 2.7.2 rollback is the gate working —
[changelog.md](changelog.md)). No transitive network deps.

## 7. Reporting

Personal educational project — no bounty/SLA. Open an issue at
https://github.com/Arvind826688/GlassDo/issues; for anything you'd rather not
post publicly, say so in the issue and the maintainer will follow up. The
pre-existing `SECURITY.md` covers the disclosure-process stance.
