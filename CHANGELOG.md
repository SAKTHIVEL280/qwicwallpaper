# Changelog

All notable changes to this project will be documented in this file.

## [3.0.1] - 2026-04-11

### Added

- Open-source project documentation set (README, CONTRIBUTING, SECURITY, CODE_OF_CONDUCT, LICENSE).
- GitHub community health files and templates.
- CI and release workflow foundations.
- Operational logging to %APPDATA%/Qwic/Qwic.log for diagnostics.

### Changed

- build.bat now outputs to dist/QwicWallpaper.exe and fails with clear lock-file guidance.
- Global keyboard hook installation now validates errors instead of failing silently.
- Wallpaper manager concurrency around image list/index handling is thread-safe.
- Lock screen PowerShell path handling is hardened for apostrophes.

### Fixed

- Build instability when output executable was in use by a running process.
- Silent failure paths now log context for troubleshooting.
