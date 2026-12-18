# GlassDo

<p align="center">
  <img src="GlassDo.png" alt="GlassDo Logo" width="128" height="128">
</p>

A transparent routine timer and focus overlay application for Windows built with WinUI 3 and .NET 8.

**Status:** Available (Windows 10/11 WinUI 3 desktop application + Inno Setup installer script)

## Key Capabilities

- **Routine Management** (`Models/Routine.cs`, `Models/RoutineStep.cs`, `Views/EditRoutinePage.xaml`): Create multi-step timed routines with auto-advance and scheduling.
- **Compact Overlay Mode** (`Views/CompactPlayerPage.xaml`, `Views/CompactLibraryPage.xaml`): Floating always-on-top mini player with adjustable window transparency.
- **History & Persistence** (`Models/RoutineHistory.cs`, `Services/FileService.cs`, `Services/TrayIconService.cs`): Tracks routine completions, JSON import/export, and system tray integration.
- **MVVM Architecture**: Built with `CommunityToolkit.Mvvm` across dedicated `ViewModels/` and `Views/`.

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

## Tech Stack
- C# 12, .NET 8, WinUI 3 (`Microsoft.WindowsAppSDK` 1.6), `CommunityToolkit.Mvvm` 8.2.2, Inno Setup (`GlassDo.iss`).

## License
No license file is currently present in this repository.