# Window Manager for Command Palette

A small, Raycast-style window management extension for Microsoft PowerToys Command Palette.

## Commands

- Almost Max (configurable physical-pixel margin, default 32 px)
- Center Window
- Size 80 and Size 60 (percentage of the display work area, centered)
- Left, right, top, and bottom halves
- Four screen quarters
- Move to next or previous display while preserving relative geometry
- Restore Previous Bounds (toggles between the last two bounds)

Each command is exposed at the top level so Command Palette can assign it an alias or global hotkey.

## Design

The Command Palette layer only dispatches actions. Window selection, monitor work-area discovery, normalized rectangle calculations, and Win32 calls live under `WindowManager/Windowing` and `WindowManager/Interop`.

The executable declares Per-Monitor DPI Awareness V2 and always calculates layouts from `MONITORINFO.rcWork`, excluding taskbars and other reserved desktop areas. Because Command Palette owns the foreground while a command runs, the target finder walks the foreground Z-order and skips Command Palette, shell, cloaked, minimized, and tool windows.

## Build and deploy

Requirements:

- Windows 11 with Developer Mode enabled
- PowerToys with Command Palette enabled
- Visual Studio 2022 or newer with WinUI / Windows App SDK tooling
- .NET 10 SDK

Open `WindowManager.slnx`, select `x64` or `ARM64`, then use **Build > Deploy WindowManager**. Building without deploying does not register the packaged extension.

After deployment, run **Reload Command Palette Extension** from Command Palette. Configure the Almost Max margin from the extension settings. Global hotkeys can be assigned under Command Palette settings > Extensions > Installed.

## Verification

Run the platform-independent geometry checks:

```powershell
dotnet run --project .\WindowManager.Core.Tests\WindowManager.Core.Tests.csproj
```

Build the extension for the current machine:

```powershell
dotnet build .\WindowManager\WindowManager.csproj -p:Platform=x64
```

Moving elevated windows is subject to Windows integrity-level restrictions. Run PowerToys elevated if commands must control elevated applications.
