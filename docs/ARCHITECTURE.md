# Architecture

## Runtime Model

Qwic is a tray-first Windows desktop utility combining:

- WinForms for tray integration
- WPF for settings and overlay UI
- Win32 P/Invoke for keyboard hooks and wallpaper APIs

## Startup Flow

1. Program.Main initializes WPF application context.
2. Settings are loaded from %APPDATA%/QwicSettings.txt.
3. WallpaperManager is initialized and optionally preloads folder images.
4. Global keyboard hook is installed.
5. Tray icon and context menu are created.
6. Optional desktop overlay is shown based on settings.
7. App runs in explicit shutdown mode until Exit is invoked.

## Component Responsibilities

### Program.cs

- Process entry point
- Lifecycle management (startup/shutdown)
- Settings persistence
- Auto-start registry integration
- Shared error logging

### GlobalHook.cs

- Installs low-level keyboard hook (WH_KEYBOARD_LL)
- Detects Space + Left/Right combinations
- Validates desktop-focused context before changing wallpaper

### WallpaperManager.cs

- Loads and sorts image files from configured folder
- Tracks current index with thread-safe access
- Applies desktop wallpaper via SystemParametersInfo
- Optionally runs lock screen update script through PowerShell

### PremiumUI.cs

- Hosts runtime-generated WPF settings window
- Binds controls to AppSettings
- Triggers save, reload, overlay refresh, and startup toggle

### OverlayWindow.cs

- Displays interactive wallpaper pagination dots
- Shows image preview popup on hover
- Auto-hides unless desktop is active

## Data and Persistence

- Settings file: %APPDATA%/QwicSettings.txt
- Diagnostic log: %APPDATA%/Qwic/Qwic.log

No application database is used.

## Threading Notes

- Keyboard hook callbacks can trigger background tasks.
- WallpaperManager protects mutable image/index state with a lock.
- WPF UI updates are marshaled through Dispatcher.

## Integration Boundaries

- Depends on Windows shell class names (Progman/WorkerW) for desktop focus checks.
- Lock screen update depends on available permissions and Windows runtime API behavior.
