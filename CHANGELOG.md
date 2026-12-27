# Changelog

All notable changes to **Unhide Tool** are documented here.
Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and [Semantic Versioning](https://semver.org/).

## [2.1.0] — 2026-12-28

### Added

- **Recovery** section (menu, toolbar button, `Ctrl+R`): read-only carving of lost photos and videos from a memory card (raw volume, administrator) or a disk-image file.
- Signature carvers with format-aware end detection for JPEG, PNG, GIF, BMP, WebP, HEIC, MP4, MOV, 3GP and AVI; still images are fully decoded before they are kept.
- Parallel, cancellable chunked scan; nested files (EXIF thumbnails, previews) inside a larger recovered file are ignored.
- SHA-256 de-duplication, EXIF / `mvhd` date extraction and organisation into `YYYY-MM-DD` / `_no_date` folders.
- `recovery-report.txt` and `recovery-files.csv` written next to the recovered files; the output folder is blocked from being on the same drive as a raw source.
- Recovery dialog fully localized in فارسی / English / Deutsch with light & dark themes; new README sections in all three languages.

## [2.0.0] — 2026-12-07

The graphical rewrite of the original console utility.

### Added

- WinForms GUI with a three-step flow: **select drive → scan → unhide** (the buttons are enforced, so the operation cannot run on the wrong drive).
- Persian, English and German UI with full RTL/LTR switching at runtime.
- Light and dark themes, following the Windows app theme on first launch.
- About dialog with version, developer, stack, UI languages and links.
- Custom application icon (16–256 px, embedded in the executable).
- Results list with attribute codes (`H`, `S`, `D`, `A`), progress reporting and live status bar.
- Cancellable background scan (`BackgroundWorker`).
- Preview-only mode (scan and list without changing anything).
- Attribute backup written to `%TEMP%\UnhideTool\backup-YYYYMMDD-HHMMSS.txt` before any change.
- Per-item error log (first 50 errors) and backup path in the log panel.
- Keyboard shortcuts: `Ctrl+1/2/3` language, `Ctrl+L`/`Ctrl+D` theme, `F5` refresh, `F1` About, `Ctrl+Q` quit.
- Command-line switches: `[drive]`, `--lang=fa|en|de`, `--theme=light|dark`, `--about`, `--help`.
- Settings persistence in `%APPDATA%\UnhideTool\settings.ini`.
- One-command build script using the built-in .NET Framework compiler; GitHub Actions workflow.
- Documentation in English, Persian and German.

### Changed

- The unhide engine now lives in a reusable `Engine` class (scan / apply / backup).
- Default skip list kept and documented: `System Volume Information`, `$RECYCLE.BIN`, `.Trashes`, `desktop.ini`, `.temp-*`.
- Long paths (≥ 240 chars) are handled through the `\\?\` prefix.

### Security

- Only `Hidden` and `System` bits are cleared. No file is deleted, moved, renamed, opened for writing or overwritten.
- Junction points, symbolic links and other reparse points are not followed.
- No network access, no installer, no third-party dependencies.

## [1.0.0] — 2026-12-07

### Added

- Initial console utility (Persian messages) that scans a drive and removes the Hidden/System attributes.
- `--all` to include system folders, `--dry-run`/preview behaviour, cancel on key press, and attribute backup.

[2.0.0]: https://github.com/A-z-exe/UnhideTool/releases/tag/v2.0.0
[1.0.0]: https://github.com/A-z-exe/UnhideTool/releases/tag/v1.0.0
