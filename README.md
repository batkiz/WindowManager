# Window Manager for Command Palette

> [English](README.md) | [简体中文](README.zh-CN.md)

A small, Raycast-style window management extension for Microsoft PowerToys Command Palette. All commands work on the monitor that currently contains the focused window, and always respect the monitor work area (taskbars and reserved areas are excluded).

## Commands

| Command | What it does |
| --- | --- |
| Almost Max | Center at 90% of the work area's width and height by default |
| Reasonable Size | Center at 60% by default, up to 1025 × 900 device-independent pixels |
| Center Window | Center without changing the window size |
| Size 80 / Size 60 | Resize to 80% / 60% of the work area, centered |
| Left / Right / Top / Bottom Half | Snap to a half of the current display |
| Top Left / Top Right / Bottom Left / Bottom Right | Snap to a quarter of the current display |
| Move to Next / Previous Display | Move to the adjacent monitor, preserving relative size and position |
| Restore Previous Bounds | Toggle the focused window between its last two bounds |

Every command is exposed at the top level, so Command Palette can assign it an alias or a global hotkey.

## Requirements

- Windows 10/11 with recent [PowerToys](https://github.com/microsoft/PowerToys) (Command Palette enabled)
- To sideload the MSIX releases: **Developer Mode enabled** (Settings > Privacy & security > For developers), because the packages [are not signed](#signing-and-distribution)

## Install

### 1. One-command install (recommended)

```powershell
powershell -ExecutionPolicy Bypass -Command "irm https://raw.githubusercontent.com/batkiz/WindowManager/main/scripts/install.ps1 | iex"
```

The script downloads the newest `win-x64` or `win-arm64` MSIX from the [releases page](https://github.com/batkiz/WindowManager/releases), enables Developer Mode when it can, and installs the package. You can also pin a version:

```powershell
git clone https://github.com/batkiz/WindowManager.git
.\WindowManager\scripts\install.ps1 -Version v0.1.0
```

### 2. Manual install

1. Open the latest release on GitHub and download the MSIX matching your CPU: `WindowManager-<version>-win-x64.msix` for Intel/AMD, `WindowManager-<version>-win-arm64.msix` for ARM64.
2. Enable Developer Mode if the install is rejected.
3. Double-click the MSIX, or run `Add-AppxPackage .\WindowManager-0.1.0-win-x64.msix` in PowerShell.

### 3. Build from source

```
dotnet build .\WindowManager\WindowManager.csproj -p:Platform=x64
```

For development, open `WindowManager.slnx` in Visual Studio 2022+, select `x64` (or `ARM64`), and use **Build > Deploy WindowManager**. Requirements: .NET 10 SDK, Windows App SDK tooling, and Developer Mode for deployment.

## Using the extension

Open Command Palette. The Window Manager commands appear under the `Window Manager` provider; if the provider is not visible after installing, restart Command Palette or run **Reload Command Palette Extension**. Assign aliases or global hotkeys in Command Palette settings > Extensions > Installed.

Two settings are exposed on the extension's Settings page:

- **Almost Max size** — enter a percentage such as `90%`, or a plain number from 0 to 500 for a margin in physical pixels. Existing pixel settings still apply.
- **Reasonable Size percentage** — set the width and height percentage (1–100). The size cap scales with the monitor DPI.
- **Remember previous bounds** — enables the `Restore Previous Bounds` toggle.

Note: Moving elevated windows is subject to Windows integrity-level restrictions. Run PowerToys elevated if the extension must manage elevated applications.

## Development

Run the platform-independent geometry checks:

```powershell
dotnet run --project .\WindowManager.Core.Tests\WindowManager.Core.Tests.csproj
```

Code layout:

```
WindowManager/
  Commands/   Command Palette command items
  Interop/    Win32 P/Invoke surface
  Settings/   JSON-backed extension settings
  Windowing/  Window discovery, monitors, and normalized layouts
```

Pushing a `v*` tag triggers the Release workflow: it builds x64 and ARM64 MSIX packages and attaches them to a GitHub Release.

## Signing and distribution

The automated packages are built unsigned, so sideloading needs Developer Mode. To make the extension installable with one click for every user:

- publish the package on the Microsoft Store, or
- sign the MSIX with a trusted certificate and submit a [winget](https://github.com/microsoft/winget-pkgs) package.

Once the package is available through the Store or winget, submit it to the [Command Palette gallery](https://github.com/microsoft/CmdPal-Extensions) so users can install it directly from Command Palette.

## License

[MIT](LICENSE)
