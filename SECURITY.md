# Security Policy

## Supported Versions

Qwic Wallpaper is maintained on the main branch and latest tagged release.

## Reporting a Vulnerability

If you discover a security issue:

1. Do not open a public issue with exploit details.
2. Contact the maintainer privately through GitHub security advisory or direct contact.
3. Include reproduction details, impact, and affected versions.

## Expected Response

- Initial triage target: within 7 days
- Status updates: periodic until resolution
- Fix release: as soon as safely possible after validation

## Security Notes for This Project

- This application uses low-level keyboard hooks.
- It writes local settings/log files under the user profile.
- It does not contain network communication code by default.
