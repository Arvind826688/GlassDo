# Terms of Service

**Effective date:** 2026-12-19 · **Project:** GlassDo · **Maintainer:**
Arvind826688 (UnnatSystems)

These terms govern use of the GlassDo **source code, binaries, installer, and
repository services** (issues, PRs, CI). By cloning, building, installing, or
contributing, you agree to them. **The repository currently carries no
LICENSE file** — until one is added (roadmap §3), default copyright terms
apply: all rights reserved by the author, with the author's implicit
permission for personal/educational use of the code as published.

## 1. What this software is (and is not)

A **local Windows routine timer** with a transparent compact overlay: timed
multi-step routines, recurrence, completion history, JSON import/export. It
is not: a medical/behavioral-change product, a cloud service, or a
productivity guarantee.

## 2. Acceptable use

For repository services (issues, PRs, Actions):

- Be civil; no harassment, hate, or abuse ([GitHub Community Guidelines](https://docs.github.com/en/site-policy/github-terms/github-community-guidelines) as baseline).
- No spam, advertising, or off-topic flooding; no malicious payloads; no CI
  abuse.
- Do not attach real routine data reflecting personal schedules to issues —
  synthetic examples only.

The maintainer may remove content or restrict repository features for
violations.

## 3. Contributions

- Welcome within the documented scope ([plan.md](plan.md) §2) — check
  [roadmap.md](roadmap.md) and [decisions.md](decisions.md) first (reminders
  and sync are plan revisions; ADR-GD-4).
- Contribution licensing awaits the LICENSE decision (§1) — by opening a PR
  you agree your contribution will be licensed under whatever license the
  maintainer selects.
- Conventions: [commits.md](commits.md); model/service changes need tests in
  the same change once roadmap §1 lands; architectural proposals go through
  an ADR entry.

## 4. Warranty and liability

Provided **"AS IS", WITHOUT WARRANTY OF ANY KIND** (and without a license
grant beyond the implicit personal-use permission noted in §1 until the
LICENSE lands); the authors are **not liable** for any claim or damages —
including **data loss from corrupt JSON files** (the silent-fallback behavior
is documented in [spec-errors.md](spec-errors.md) §3 — keep exports), missed
routines (reminders are not implemented), and timer drift under system
suspend (documented in [spec-engine.md](spec-engine.md) §3).

## 5. Availability

Best-effort, zero-SLA personal project. Tags/releases proposed via
[decisions.md](decisions.md) ADR-GD-5.

## 6. Third-party services

- **GitHub** hosts the project under [GitHub's Terms](https://docs.github.com/en/site-policy/github-terms/github-terms-of-service).
- The software contacts **no third-party services** — zero network
  ([privacy-policy.md](privacy-policy.md) §2).

## 7. Changes to these terms

Changes land as commits to this file with a new effective date and a
[changelog.md](changelog.md) note. Continued use of repository services after
a change constitutes acceptance.

## 8. Contact

Open an issue at https://github.com/Arvind826688/GlassDo/issues.
