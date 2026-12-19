# Spec — UX (spec-ux)

The routine-taking and management experience.

## 1. Product shape

Two modes, one purpose: **run routines without leaving your work**. The full
pages manage; the compact overlay runs. Transparency and always-on-top are
the differentiators.

## 2. Screen inventory

| Screen | Contents |
|---|---|
| Library | routine cards (icon, title, total duration, recurrence label) + create/edit entry |
| Player (full) | step title, big countdown, per-step progress bar, total progress bar, step counter, controls (start/pause/skip/back) |
| Compact player | the same countdown/controls in a small always-on-top transparent window |
| Compact library | mini routine switcher |
| Edit routine | title, icon, step list (add/remove/reorder, durations), recurrence picker, scheduled time |
| History | completion entries (most-recent-first) |
| Settings | transparency, always-on-top, options |

## 3. Interaction rules

### Running a routine
- Load → step 1 countdown starts on Start (explicit start, no accidental
  begin).
- Auto-advance at zero — no user action needed per step (the product's core).
- Pause/Resume freezes the countdown; Skip jumps forward; Back returns a
  step.
- Completion raises the app's completion event → history entry written.
- Compact mode keeps the countdown floating above other apps (always-on-top)
  with transparency so it doesn't obscure work.

### Managing routines
- Create/edit via the editor: title, emoji icon, ordered steps with
  durations, recurrence (days picker), optional scheduled time.
- Recurrence labels in the library communicate the schedule at a glance
  (Daily/Weekdays/Weekends/day list).
- Import/Export JSON for sharing/backing up routines; imports get fresh ids
  and cleared completion state.

### Feedback
- Progress bars give within-step and overall context.
- Step counter text ("Step 2 of 5") anchors position.
- History grows only on real completions.

## 4. UX principles

1. **Glanceable** — the compact overlay shows countdown + step name at a
   glance; nothing else competes.
2. **Non-blocking** — transparency + always-on-top means the routine overlays
   work rather than replacing it.
3. **Zero-friction recurrence** — due-state filtering (IsDueToday) means the
   library shows what matters today.
4. **Local-first** — everything works offline; files are human-inspectable.

## 5. UX anti-goals (scope)

No notifications (roadmap-proposed only), no sounds mid-routine, no account
or sync, no themes beyond the Fluent default, no widgets (compact overlay is
the widget). Scope in [plan.md](plan.md) §2.
