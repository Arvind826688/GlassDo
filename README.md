# GlassDo ⏱️

<p align="center">
  <img src="GlassDo.png" alt="GlassDo Logo" width="128" height="128">
</p>

A beautiful, transparent routine timer app for Windows built with WinUI 3.

![Windows](https://img.shields.io/badge/Windows-0078D6?style=flat&logo=windows&logoColor=white)
![WinUI 3](https://img.shields.io/badge/WinUI_3-5C2D91?style=flat&logo=.net&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=flat&logo=dotnet&logoColor=white)

## ✨ Features

### 🎨 Beautiful Design
- **Glassmorphism UI** - Transparent acrylic backdrop with blur effect
- **Pastel colors** - Purple, pink, blue, mint accent palette
- **Rounded corners** - Modern pill-shaped buttons and cards (24px radius)
- **Light/Dark theme** - Toggle with one click

### ⏱️ Routine Management
- **Create routines** - Add custom routines with multiple timed steps
- **Recurring schedules** - Set routines to repeat on specific days
- **Step timers** - Each step has its own countdown timer
- **Auto-advance** - Automatically moves to next step when timer completes

### 📌 Compact Mode
- **Overlay mode** - Small floating window stays on top
- **Minimal footprint** - See your routine while working in other apps
- **Quick access** - Toggle with pin button in title bar

### 🎚️ Transparency Control
- **Adjustable opacity** - Slider in settings (0-100%)
- **Auto-fade** - Window is transparent when idle, opaque when focused
- **True transparency** - See through to apps behind

### 📁 Import/Export
- **Export routines** - Save all routines to JSON file
- **Import routines** - Load routines from JSON
- **Shareable** - Send routines to friends

### 📊 History
- **Track completions** - See when you completed each routine
- **Duration tracking** - How long each session took
- **Progress display** - Steps completed vs total

---

## 🚀 Getting Started

### Requirements
- Windows 10/11 (version 1903 or later)
- .NET 8.0 SDK

### Build & Run
```powershell
cd GlassDo
dotnet build -p:Platform=x64
dotnet run -p:Platform=x64
```

### Build Installer
To create a Windows installer for distribution:

1. **Install Inno Setup** (one-time):
   ```powershell
   winget install JRSoftware.InnoSetup
   ```

2. **Run the build script**:
   ```powershell
   .\build-installer.ps1
   ```

3. The installer will be created at `installer\GlassDoSetup-1.0.0.exe`

---

## 📖 Usage

### Creating a Routine
1. Click **+ New Routine** on the Library page
2. Enter a title and emoji icon
3. Add steps with durations (in seconds)
4. Optionally enable recurring schedule
5. Click **Save**

### Running a Routine
1. Click any routine in the Library
2. Press **Start** to begin the first step
3. Timer counts down automatically
4. Skip/Pause controls available
5. Routine saves to history when complete

### Compact Mode
1. Click the **📌 pin icon** in the title bar
2. Window shrinks to a small overlay
3. Click the **← back arrow** to return to normal mode

### Theme Toggle
- Click **🌙/☀️** in the title bar to switch themes

### Adjusting Transparency
1. Go to **Settings**
2. Use the **Opacity slider**
3. Lower values = more see-through

---

## 📁 JSON Import Format

Create a `.json` file with this structure:

```json
[
  {
    "id": "00000000-0000-0000-0000-000000000001",
    "title": "Morning Routine",
    "icon": "🌅",
    "steps": [
      { "title": "Wake Up", "durationSeconds": 60 },
      { "title": "Stretch", "durationSeconds": 300 }
    ],
    "isRecurring": true,
    "recurringDays": ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"]
  }
]
```

### Fields
| Field | Type | Description |
|-------|------|-------------|
| `title` | string | Routine name |
| `icon` | string | Emoji icon |
| `steps[].title` | string | Step name |
| `steps[].durationSeconds` | number | Duration in seconds |
| `isRecurring` | boolean | Repeat enabled |
| `recurringDays` | array | Day names: "Monday" through "Sunday" |

---

## ⚙️ Settings

| Setting | Description |
|---------|-------------|
| **Opacity** | Window transparency (0.1 - 1.0) |
| **Always on Top** | Keep window above other apps |
| **Minimize to Tray** | Hide to system tray on close |
| **Play Sound** | Audio notification on step complete |
| **Auto-Start Next** | Automatically begin next step |
| **Dark Theme** | Enable dark mode |

---

## 🛠️ Tech Stack

- **WinUI 3** - Modern Windows UI framework
- **CommunityToolkit.Mvvm** - MVVM pattern implementation
- **.NET 8** - Runtime platform
- **DesktopAcrylicBackdrop** - Glass transparency effect
- **Win32 Interop** - Native window transparency control

---

## 📄 License

MIT License - Feel free to use and modify!
