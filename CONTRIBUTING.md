# Contributing to Qwic Wallpaper

Thanks for contributing.

## Development Setup

1. Use Windows 10/11.
2. Clone the repository.
3. Run build.bat.
4. Run dist/QwicWallpaper.exe.

## Branch and PR Rules

- Create small, focused pull requests.
- Explain user impact and testing steps in the PR description.
- Keep behavior changes intentional and documented.
- Avoid unrelated formatting-only changes.

## Code Guidelines

- Preserve existing coding style and naming unless refactoring is part of the change.
- Handle failures explicitly; avoid silent catch blocks.
- Keep UI behavior responsive and desktop-safe (no focus stealing).

## Testing Expectations

Until automated tests are added, include manual validation notes in every PR:

- Startup and tray behavior
- Wallpaper switching hotkeys on desktop
- Settings save/load behavior
- Overlay visibility and interaction
- Lock screen sync (if touched)

## Commit Message Suggestions

Use clear commit messages, for example:

- fix: prevent build output lock conflicts
- feat: add release workflow for tagged builds
- docs: add security policy and contribution guide

## Reporting Issues

Please use issue templates for bugs and feature requests.
