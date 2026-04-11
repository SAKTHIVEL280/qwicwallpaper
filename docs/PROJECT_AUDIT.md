# Qwic Wallpaper Technical Audit

Date: 2026-04-11

## Executive Summary

Qwic is a practical Windows utility with clear core value: fast desktop wallpaper cycling via keyboard shortcuts and tray-first behavior.

The codebase is small and understandable, with direct Win32 integration and minimal external complexity. It is suitable for open-source publication.

## Strengths

- Focused scope with user-visible utility
- Low dependency footprint
- Responsive desktop interaction model
- No embedded network or telemetry code

## Findings (Ordered by Severity)

### High Severity

- None identified in current code review.

### Medium Severity

1. No automated tests currently exist.
   - Risk: regressions in keyboard hook behavior, overlay interaction, and settings persistence.
   - Recommendation: add smoke tests where possible and scripted manual test matrix in CI documentation.

2. Lock screen update path invokes a PowerShell command with ExecutionPolicy Bypass.
   - Risk: environmental failures on enterprise-managed systems and increased scrutiny from security-conscious users.
   - Recommendation: keep feature optional (already true), document limitations clearly, and add explicit failure messaging in UI in future release.

3. Desktop-active detection relies on class names (Progman/WorkerW).
   - Risk: non-standard shells or future Windows shell changes may bypass shortcut/overlay assumptions.
   - Recommendation: maintain this as a known compatibility boundary and re-check behavior each major Windows release.

### Low Severity

1. Runtime-generated XAML in code is harder to maintain than separated XAML files.
   - Recommendation: consider moving to dedicated XAML resources when feature set stabilizes.

2. Plain-text settings file format has no schema versioning.
   - Recommendation: move to JSON with a version field in a future update.

3. No installer/signing pipeline yet.
   - Recommendation: add Authenticode signing and optional MSI/Inno setup packaging for trusted distribution.

## Improvements Completed In This Pass

- Added centralized error logging to %APPDATA%/Qwic/Qwic.log
- Hardened keyboard hook install/uninstall behavior
- Hardened concurrent image index/list operations
- Escaped apostrophes in lock-screen PowerShell path handling
- Improved build script reliability and artifact pathing
- Added open-source governance docs and release automation foundation

## Release Readiness Verdict

Ready for public GitHub release with transparent known limitations.

Primary gap after this pass: automated tests and optional signed installer flow.
