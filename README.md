# README — GlassDo

<p align="center">
  <img src="GlassDo.png" alt="GlassDo Logo" width="128" height="128">
</p>

A transparent routine timer and focus overlay application for Windows built
with WinUI 3 and .NET 8.

[![CI](https://github.com/Arvind826688/GlassDo/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Arvind826688/GlassDo/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-8-blue)
![License](https://img.shields.io/badge/license-TODO-yellow)

**Status:** Available (Windows 10/11 WinUI 3 desktop application + Inno Setup
installer script). CI builds on Windows; runtime UI paths are traced-in-source
with model/service tests on the roadmap ([plan.md](plan.md) §3).

## Key Capabilities

- **Routine Management** (`Models/Routine.cs`, `Models/RoutineStep.cs`,
  `Views/EditRoutinePage.xaml`): Create multi-step timed routines with
  auto-advance and scheduling.
- **Compact Overlay Mode** (`Views/CompactPlayerPage.xaml`,
  `Views/CompactLibraryPage.xaml`): Floating always-on-top mini player with
  adjustable window transparency.
- **History & Persistence** (`Models/RoutineHistory.cs`,
  `Services/FileService.cs`, `Services/TrayIconService.cs`): Tracks routine
  completions, JSON import/export, and system tray integration.
- **Recurring schedules**: daily / weekdays / weekends / specific days, with
  due-today logic and completed-today suppression.
- **MVVM Architecture**: Built with `CommunityToolkit.Mvvm` across dedicated
  `ViewModels/` and `Views/`.

## Architecture

```mermaid
flowchart TD
    Views["WinUI 3 Views (Library, Player, CompactPlayer, EditRoutine, History, Settings)"] --> VMs["CommunityToolkit.Mvvm ViewModels"]
    VMs --> Models["Models (Routine, RoutineStep, RoutineHistory, AppSettings)"]
    VMs --> Services["Services (FileService, TrayIconService)"]
```

## Quick Start

### Prerequisites
- Windows 10 (1809+) or Windows 11
- .NET 8 SDK (`net8.0-windows10.0.22621.0`) and Windows App SDK 1.6

### Build & Run
```powershell
dotnet build GlassDo.csproj -c Release
dotnet run --project GlassDo.csproj
```

## Project Documentation

| Document | Purpose |
|---|---|
| [plan.md](plan.md) | Objectives, scope, requirements, milestones |
| [roadmap.md](roadmap.md) | Future work, in scope |
| [changelog.md](changelog.md) | Version history (Keep a Changelog) |
| [spec-engine.md](spec-engine.md) | Player/timer engine |
| [spec-backend.md](spec-backend.md) | Components, services, build |
| [spec-data.md](spec-data.md) | Models & persistence |
| [spec-ux.md](spec-ux.md) | UI flows (library/player/compact) |
| [spec-delivery.md](spec-delivery.md) | Packaging & installer |
| [spec-ci.md](spec-ci.md) | CI pipeline design |
| [spec-errors.md](spec-errors.md) | Error handling model |
| [spec-i18n.md](spec-i18n.md) | Localization posture |
| [spec-visual.md](spec-visual.md) | Presentation standards |
| [spec-start.md](spec-start.md) | Getting-started guide |
| [security.md](security.md) | Threat model (desktop app) |
| [privacy-policy.md](privacy-policy.md) | Data handling & privacy |
| [terms-of-service.md](terms-of-service.md) | Usage terms |
| [research-log.md](research-log.md) | Research sources & findings |
| [glossary.md](glossary.md) | Terminology |
| [decisions.md](decisions.md) | Architecture decision records |
| [commits.md](commits.md) | Commit conventions & history |
| [play-listing.md](play-listing.md) | Hands-on scenarios |

## Tech Stack
- C# 12, .NET 8, WinUI 3 (`Microsoft.WindowsAppSDK` 1.6),
  `CommunityToolkit.Mvvm`, Inno Setup (`GlassDo.iss`).

## License
No license file is currently present in this repository — adding one is
roadmap §3. Until then, all rights reserved by default despite public
availability.
