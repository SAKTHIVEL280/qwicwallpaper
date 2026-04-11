# Qwic Wallpaper

Qwic Wallpaper is a lightweight Windows tray application for fast wallpaper cycling with desktop-only keyboard controls.

The app is now open source so anyone can inspect the code, report issues, and contribute improvements.

## Core Features

- Space + Left/Right hotkeys to cycle wallpapers while on desktop
- Tray-first background behavior with optional startup launch
- Built-in settings window (WPF UI)
- Optional lock screen sync when changing wallpaper
- Optional floating dot overlay for quick wallpaper preview and selection
- Local-only settings and log files (no network traffic by design)

## Why This Project Exists

Qwic is designed for users who want very fast wallpaper browsing without opening a heavy app every time.

## Architecture Overview

- Program.cs: App bootstrap, tray icon lifecycle, settings load/save, startup integration
- GlobalHook.cs: Low-level keyboard hook and desktop-focus shortcut handling
- WallpaperManager.cs: Image indexing, desktop wallpaper switch, optional lock screen script
- PremiumUI.cs: Runtime-generated WPF settings window
- OverlayWindow.cs: Optional desktop overlay dots and image preview popups
- AssemblyInfo.cs: Metadata and versioning
- build.bat: Deterministic local build script

## Privacy and Security Notes

- No telemetry, analytics, or cloud sync
- No outbound network calls in app code
- Uses a global keyboard hook only to detect Space + Arrow combinations
- Stores settings in %APPDATA%/QwicSettings.txt
- Writes diagnostics to %APPDATA%/Qwic/Qwic.log

## System Requirements

- Windows 10 or Windows 11
- .NET Framework 4.8 runtime (or compatible .NET Framework installation)
- PowerShell available for optional lock screen sync feature

## Download and Run

1. Open GitHub Releases for this repository.
2. Download the latest release zip.
3. Extract and run QwicWallpaper.exe.
4. Use the tray icon to open Settings.

## Build From Source

```bat
build.bat
```

Build output:

- dist/QwicWallpaper.exe

## Usage

- Run normally: QwicWallpaper.exe
- Run minimized/background mode: QwicWallpaper.exe -background

Hotkeys (desktop focused only):

- Space + Left: previous wallpaper
- Space + Right: next wallpaper

## Configuration Files

- Settings: %APPDATA%/QwicSettings.txt
- Logs: %APPDATA%/Qwic/Qwic.log

## Known Limitations

- Windows-only implementation
- Lock screen updates may fail on some corporate-managed systems due to policy restrictions
- No automated test suite yet (manual validation currently used)

## Contributing

See CONTRIBUTING.md for development and PR expectations.

## Security Reporting

See SECURITY.md for vulnerability reporting guidance.

## License

MIT License. See LICENSE.
