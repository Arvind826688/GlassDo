# Spec — i18n (spec-i18n)

Localization posture for the WinUI 3 app.

## 1. Current state (and why)

- **UI language:** English only — WinUI 3 XAML strings and default routine
  titles are English.
- **No resource infrastructure** — no `.resw` files, no Multilingual App
  Toolkit. WinUI's resource system (`Resources.resw` + x:Uid) is the migration
  path if ever needed ([decisions.md](decisions.md) ADR-GD-6).

## 2. What is already locale-safe

| Aspect | State |
|---|---|
| Time formatting | explicit custom formats (`h\:mm\:ss`, `mm\:ss`) — no locale drift |
| Dates | stored ISO (`DateTime.Now` local for user-facing, JSON ISO for persistence); no locale parsing |
| JSON | System.Text.Json camelCase + string enums — stable across locales |
| Day names in `RecurringDisplay` | derived from `DayOfWeek` enum via `ToString()[..3]` — **culture-sensitive** (documented quirk: the display follows the OS locale even though UI labels are English) |
| Icon/emoji | Unicode, locale-free |
| Durations | integer seconds — no float/locale issues |

## 3. Boundaries (documented, accepted)

- `RecurringDisplay` day-name shortening is the one locale-leaky display
  string (DayOfWeek ToString). Cosmetic; documented rather than fixed to keep
  the property pure ([spec-engine.md](spec-engine.md) §2).
- Default routine titles are English seeds — user-editable content, so seeds
  are just samples.
- The export-quirk: `ExportRoutinesToJson` omits the string-enum converter,
  so `DayOfWeek` exports as numbers while imports accept both (import uses
  the converter). Documented in [spec-errors.md](spec-errors.md) §6.

## 4. Rules for contributors

1. New XAML strings: if localization is ever planned, use `x:Uid` from the
   start — retrofit is mechanical but larger.
2. Keep all date/time formatting explicit (`ToString(@"mm\:ss")` style).
3. Never parse dates/times with locale-dependent formats.
4. Enum display strings: prefer explicit maps over `ToString()` if
   consistency matters.

## 5. Revisit triggers

Open an ADR before localizing if: a non-English user base requests it; the
app ships via the Store (store listing expectations); or reminders (ADR-GD-4)
add localized notification text. Estimated shape: `Resources.resw` + `x:Uid`
across the 8 pages — a MINOR release ([spec-delivery.md](spec-delivery.md) §6).
