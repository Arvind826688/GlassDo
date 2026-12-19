# Spec — Delivery (spec-delivery)

Packaging, installer, release process.

## 1. Packaging shape

| Aspect | Value |
|---|---|
| Layout | single-project WinUI 3 app |
| Deployment model | **unpackaged** (`WindowsPackageType=None`) + self-contained WinAppSDK — EXE runs without MSIX/store or preinstalled runtime |
| Installer | `GlassDo.iss` (Inno Setup) via `build-installer.ps1` |
| RIDs | x86, x64, ARM64 (publish profiles `win-$(Platform).pubxml`) |
| Version | in csproj (1.0.0-era) |

## 2. Release process (checklist)

1. CI green (build + tests once roadmap §1 lands).
2. `build-installer.ps1` → publish + Inno compile → setup EXE.
3. [changelog.md](changelog.md) updated with date + compare link.
4. Version bumped in `GlassDo.csproj` + `GlassDo.iss` (kept in sync).
5. Tag `vX.Y.Z` + GitHub release with the installer attached (proposed —
   [decisions.md](decisions.md) ADR-GD-5).

## 3. Unpackaged WinUI 3 notes

- Self-contained WinAppSDK means the output includes the runtime — larger
  publish, zero client prerequisites.
- Unpackaged apps must run the WinAppSDK runtime initializer (handled by the
  SDK's auto-init in this configuration).
- Per [Microsoft's unpackaged distribution guidance](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/unpackage-winui-app),
  single-file EXE publish is supported on WinAppSDK 1.5+ — a candidate for
  simplifying the artifact (researched, not required).

## 4. Environment matrix

| Environment | Status |
|---|---|
| Windows 11 + .NET 8 SDK (CI) | ✅ verified |
| Windows 10 1809+ | supported by `TargetPlatformMinVersion` |
| Other OS | not supported (WinUI 3) |

## 5. Release versioning

SemVer: MAJOR = breaking data-format changes (routines.json shape) or WinAppSDK
min-version jumps; MINOR = features (reminders, editor UX); PATCH = fixes.

## 6. Dependency policy

| Package | Version | Policy |
|---|---|---|
| CommunityToolkit.Mvvm | 8.2.2 → 8.4.2 (Dependabot, green) | minor bumps fine |
| Microsoft.Windows.SDK.BuildTools | 10.0.26100.1 → newer (green) | fine |
| Microsoft.WindowsAppSDK | 1.6.240923002 (**2.7.2 bump failed — rolled back**) | bump deliberately across tested majors ([roadmap.md](roadmap.md) §4) |

## 7. Compatibility

- Windows 10 1809+ / 11 (platform-min declared).
- Self-contained output targets the RID it was published for (x86/x64/ARM64).

## 8. Rollback

Uninstaller (Inno) or delete the folder (portable); data lives in
`%LOCALAPPDATA%\GlassDo` and survives app removal — delete explicitly for
full erasure ([privacy-policy.md](privacy-policy.md) §3).
