# Play Listing — Hands-on Scenarios

Guided, self-verifying scenarios for GlassDo. Each play: goal, steps,
expected outcome. (No automated tests exist yet — Plays 2, 4, and 5 are
exactly what roadmap §1 turns into xUnit cases.)

## Play 1 — First routine on the seeded library

- **Goal:** the core loop.
- **Steps:** `dotnet run --project GlassDo.csproj` → Library shows the three
  seeded routines → open **Pomodoro Focus** (🍅) → Start.
- **Expected:** "Deep Work" counts down from 25:00 with the per-step bar
  filling; at zero it auto-advances to "Short Break" (05:00); step counter
  reads "Step 2 of 2"; total progress advances.
- **Covers:** FR-9, FR-10 ([plan.md](plan.md) §3).

## Play 2 — Recurrence logic by observation

- **Goal:** verify `IsDueToday` without reading code.
- **Steps:** create a routine, set recurrence to **Weekends**, complete it
  today (Saturday) → restart the app.
- **Expected:** on the same weekend day after completion the routine shows as
  done/not-due per `IsDueToday` (completed-today suppression); on a weekday
  it isn't highlighted as due.
- **Automated by (planned):** roadmap §1's `IsDueToday` cases.

## Play 3 — Compact overlay while working

- **Goal:** the product's differentiator.
- **Steps:** start a routine → switch to Compact player → open a fullscreen
  app behind it.
- **Expected:** the transparent mini player floats above, showing the
  countdown; transparency keeps your work visible; controls remain usable.
- **Covers:** FR-11.

## Play 4 — Import/export round-trip

- **Goal:** the sharing contract.
- **Steps:** Export routines to JSON → edit the file's titles → Import.
- **Expected:** imported routines have **new GUIDs** and cleared
  `lastCompletedDate` (fresh habits, not history inheritance).
- **Mechanics:** [spec-data.md](spec-data.md) §3.

## Play 5 — Corrupt-file fallback

- **Goal:** the silent-fallback contract.
- **Steps:** close the app → corrupt `routines.json` (add `{{`) → relaunch.
- **Expected:** app starts with the three **default** routines (silent
  fallback); back up via export first if you care about your data.
- **Documented trade-off:** [spec-errors.md](spec-errors.md) §3.

## Play 6 — Pause/resume/skip flow

- **Goal:** player controls.
- **Steps:** start a routine → Pause (countdown freezes, bar holds) → Resume
  → Skip (next step loads, previous counted) → Back (previous step reloads
  with full duration).
- **Expected:** controls behave per the state machine
  ([spec-engine.md](spec-engine.md) §1).

## Play 7 — Tray + window lifecycle

- **Goal:** the app lives in the tray.
- **Steps:** close the main window (to tray) → reopen from the tray icon.
- **Expected:** state preserved; tray icon remains while running.

## Play 8 — History grows only on completion

- **Goal:** the completion contract.
- **Steps:** start a routine → abandon mid-way (Back/exit) → check History →
  complete a routine fully → check again.
- **Expected:** abandoned runs add nothing; a completed run inserts an entry
  at the top (most-recent-first).

## Play 9 — Multi-architecture build

- **Goal:** RID coverage.
- **Steps:** `dotnet publish -c Release -r win-x64` (and arm64 if hardware
  allows).
- **Expected:** self-contained output including the WinAppSDK runtime
  ([spec-delivery.md](spec-delivery.md) §3).

## Play 10 — Contributor onboarding path

- **Goal:** clone → green → first change.
- **Steps:**
  1. Plays 1–2. 2. `dotnet build` green.
  3. Read [plan.md](plan.md) §2 (local-only; no reminders-as-product) +
     [decisions.md](decisions.md) (ADR-GD-2 timer trade-off, ADR-GD-3
     fallback trade-off).
  4. Take a [roadmap.md](roadmap.md) item — §1's model/FileService tests are
     the natural start; follow [commits.md](commits.md).
- **Exit:** CI green on your branch ([spec-ci.md](spec-ci.md)).
