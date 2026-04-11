# Release Checklist

## Pre-Release

1. Confirm build succeeds locally with build.bat.
2. Verify dist/QwicWallpaper.exe launches and tray icon appears.
3. Run manual validation matrix:
   - Settings save/load
   - Space + Left/Right wallpaper switching on desktop
   - Overlay enable/disable and left/right position
   - Auto-start enable/disable
   - Lock screen sync (optional)
4. Update CHANGELOG.md with release notes.
5. Bump AssemblyVersion/AssemblyFileVersion in AssemblyInfo.cs if needed.

## Tag and Publish

1. Commit all release changes.
2. Create annotated tag (example: v3.0.1).
3. Push main and tags to GitHub.
4. Wait for Release workflow completion.
5. Validate uploaded zip and sha256 files in GitHub Release.

## Post-Release

1. Smoke test downloaded release artifact.
2. Open a "Known Issues" tracking issue if needed.
3. Plan next milestone from user feedback and opened issues.
