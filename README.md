<p align="center">
  <img src="assets/banner.png" alt="Unhide Tool — reveal hidden files and folders on Windows" width="100%">
</p>

<h3 align="center">Unhide Tool</h3>

<p align="center">
  <b>Reveal hidden files and folders on Windows drives — without deleting, moving or overwriting anything.</b><br>
  Persian · English · Deutsch &nbsp;|&nbsp; light &amp; dark themes &nbsp;|&nbsp; one portable <code>.exe</code>
</p>

<p align="center">
  <b>English</b> · <a href="README.fa.md">فارسی</a> · <a href="README.de.md">Deutsch</a>
</p>

<p align="center">
  <img alt="Windows 7–11" src="https://img.shields.io/badge/platform-Windows%207%20%7C%208%20%7C%2010%20%7C%2011-0078D6?logo=windows&logoColor=white">
  <img alt="C# 5" src="https://img.shields.io/badge/C%23-5.0-239120?logo=csharp&logoColor=white">
  <img alt=".NET Framework 4.x" src="https://img.shields.io/badge/.NET%20Framework-4.x-512BD4">
  <img alt="Version 2.0.0" src="https://img.shields.io/badge/version-2.0.0-5B6CFF">
  <img alt="MIT License" src="https://img.shields.io/badge/license-MIT-green">
  <a href="https://github.com/A-z-exe/UnhideTool/actions/workflows/build.yml"><img alt="Build" src="https://github.com/A-z-exe/UnhideTool/actions/workflows/build.yml/badge.svg"></a>
</p>

---

## Why this tool?

A USB stick that was used on an infected Windows machine often comes back with the same symptom: the folders are still there, the disk is not full of junk, but Explorer shows almost nothing. The files were not deleted — the malware just set the **Hidden** and **System** attributes on them.

Generic "unhide" scripts found online tend to delete `desktop.ini`, `System Volume Information`, autorun files, or even reformat the drive. This tool does the opposite: it **only removes the Hidden and System attributes**, and writes a backup of the previous state *before* touching anything.

> Tested on a real 1.8 TB exFAT USB drive where 8 top-level folders had disappeared. All 8 became visible again; nothing was deleted or moved.

## Screenshots

| Persian UI — light theme | English UI — dark theme |
|:---:|:---:|
| <img src="assets/screenshot-fa-light.png" width="470" alt="Persian light theme"> | <img src="assets/screenshot-en-dark.png" width="470" alt="English dark theme"> |

<details>
<summary>About dialog (Persian / light &amp; English / dark)</summary>
<br>
<p align="center">
  <img src="assets/about-fa-light.png" width="360" alt="About dialog, Persian, light theme">
  &nbsp;&nbsp;
  <img src="assets/about-en-dark.png" width="360" alt="About dialog, English, dark theme">
</p>
</details>

## Features

- **Safe by design** — clears only `Hidden` and `System`. No delete, no move, no overwrite, no formatting. Ever.
- **Attribute backup** — before any change, the old attributes are saved to `%TEMP%\UnhideTool\backup-YYYYMMDD-HHMMSS.txt`.
- **Enforced three-step flow** — *select a drive → scan → unhide*. The scan and unhide buttons stay disabled until the previous step is done, so a wrong click cannot touch the wrong disk.
- **Preview-only mode** — scan and inspect everything without writing a single attribute.
- **Three languages** — فارسی (full RTL layout), English and Deutsch, switchable at runtime.
- **Light & dark theme** — follows the Windows app theme on first launch; switch any time.
- **Whole-drive scan with cancel** — recursive, fast, cancellable; reparse points (junctions/symlinks) are not followed.
- **Sensible skip list** — `System Volume Information`, `$RECYCLE.BIN`, `.Trashes`, `desktop.ini` and `.temp-*` files are left alone by default.
- **Long-path aware** — paths over 240 characters are accessed through the `\\?\` prefix.
- **Readable results** — every hit is listed with a compact attribute code (`H` hidden, `S` system, `D` directory, `A` archive) and the log records the backup path and per-item errors.
- **Zero dependencies** — a single WinForms executable, no installer, no admin rights, no network access.

## Download

Grab the latest `UnhideTool.exe` from the [**Releases**](https://github.com/A-z-exe/UnhideTool/releases/latest) page — it is a single portable file.

Project page: [**a-z-exe.github.io/UnhideTool**](https://a-z-exe.github.io/UnhideTool/) — screenshots, safety notes and the download in a browser.

> **SmartScreen:** the executable is not code-signed, so Windows may show *“Windows protected your PC”*. Click **More info → Run anyway**. The app makes no network connections.

## Usage

1. **Select a drive** — open the program and pick the drive from the list (USB drives, external disks and internal drives are all listed with label, file system and size).
2. **Scan** — press **Scan**. Hidden and system entries are counted and listed. Use **Cancel** to stop a long scan; tick **Preview only** to guarantee that nothing is modified.
3. **Unhide** — press **Unhide**, confirm the dialog, and the attributes are cleared. The status bar reports `success / failed`, and the backup path is written to the log.

If the unhidden folders still do not show up in an already-open Explorer window, press **F5** (or check *View → Show → Hidden items* — Explorer's own preference still applies to everything else).

### Options

| Option | Default | Meaning |
|---|:---:|---|
| Include system folders | off | Also scan `System Volume Information`, `$RECYCLE.BIN` and `.Trashes` (not recommended). |
| Preview only (no changes) | off | Scan and list results, but never write attributes. |
| Cancel | — | Stops a running scan immediately. |

### Keyboard shortcuts

| Keys | Action |
|---|---|
| `Ctrl+1` / `Ctrl+2` / `Ctrl+3` | فارسی / English / Deutsch |
| `Ctrl+L` / `Ctrl+D` | light / dark theme |
| `Ctrl+R` | open the Recovery section |
| `F5` | refresh the drive list |
| `F1` | About dialog |
| `Ctrl+Q` | quit |

### Command line (optional)

```text
UnhideTool.exe [drive] [--lang=fa|en|de] [--theme=light|dark] [--about]
```

```bat
UnhideTool.exe J: --lang=fa --theme=dark
```

## Recovery

The **Recovery** section (menu **Recovery**, button in the toolbar, or `Ctrl+R`) carves deleted or lost photos and videos out of a memory card or a disk-image file — **read-only**: nothing is ever written to the source.

- **Two sources** — read a removable/fixed drive directly (`\\.\X:`, needs *Run as administrator*) or a disk-image file such as `card.img` (no admin required).
- **No file system needed** — scans the raw bytes for file signatures, so it works on formatted, corrupted or RAW cards.
- **Photos** — JPEG, PNG, GIF, BMP, WebP, HEIC. Every still image is decoded and checked before it is kept; nested EXIF thumbnails and previews inside a larger file are not extracted as separate files.
- **Videos** — MP4, MOV, 3GP, AVI (container-aware, so the real end of each file is found).
- **Parallel scan** — the source is split into chunks scanned by several threads; every chunk is read-only and the scan can be cancelled at any time.
- **Duplicates & dates** — identical files are detected with SHA-256 and skipped; MP4/MOV and EXIF dates are read and files are sorted into `YYYY-MM-DD` folders (`_no_date` when no date is available).
- **Report** — `recovery-report.txt` (summary) and `recovery-files.csv` (offset, size, date, SHA-256, status of every candidate) are written next to the recovered files.
- **Output safety** — the output folder may not be on the same drive as a raw source; the output is never allowed to overlap the card being recovered.

> Raw-volume reading requires administrator rights. If access is denied, run Unhide Tool as administrator or recover from an image file instead.

## What it changes — and what it does not

**It changes:** the `Hidden` and `System` bits of the entries you confirmed, via `File.SetAttributes`.

**It never:**

- deletes, moves or renames a file or folder;
- opens, rewrites or truncates file contents;
- touches `desktop.ini`, `.temp-*`, `System Volume Information`, `$RECYCLE.BIN` or `.Trashes` unless you explicitly enable *Include system folders*;
- follows junctions, symbolic links or other reparse points;
- sends any data anywhere.

**Backup format** (`attributes<TAB>path`):

```text
# Unhide Tool backup
# drive: J:\
# date : 2026-12-07 10:02:51
# format: attributes<TAB>path
Hidden, System, Directory	J:\Kanevade
Hidden, System, Directory	J:\1404.1403
```

## Requirements

- Windows 7 / 8 / 8.1 / 10 / 11 (x86 or x64). Tested on Windows 10 22H2 x64 and on exFAT/NTFS volumes.
- .NET Framework 4.0 or newer — already present on Windows 10 and 11, nothing to install.
- No administrator rights needed for files you can normally read. If an item is owned by another account, run as administrator.

## Build from source

No SDK, NuGet or internet connection is required: the build uses the C# compiler that ships with the .NET Framework.

```powershell
git clone https://github.com/A-z-exe/UnhideTool.git
cd UnhideTool
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Output: `dist\UnhideTool.exe` (the script also prints its size and SHA-256).

<details>
<summary><b>Repository layout</b></summary>

```text
UnhideTool/
├─ src/
│  ├─ Engine.cs        scan, attribute apply, backup writer
│  ├─ L10n.cs          Persian / English / German strings
│  ├─ Theme.cs         light & dark palettes + control theming
│  ├─ MainForm.cs      main window and three-step flow
│  ├─ AboutForm.cs     About dialog (version, stack, links)
│  ├─ Settings.cs      language/theme persistence (%APPDATA%)
│  ├─ AppIcon.cs       embedded icon loader
│  ├─ Program.cs       entry point + CLI switches
│  ├─ AssemblyInfo.cs  version metadata
│  └─ app.manifest     DPI awareness + supported OS list
├─ assets/             icon, banner, screenshots
├─ docs/               project landing page (GitHub Pages, EN/FA/DE)
├─ build.ps1           one-command build
├─ .github/workflows/build.yml
└─ LICENSE
```
</details>

## FAQ

**Does it work on exFAT / FAT32 / NTFS?**
Yes. All of them support the Hidden and System attributes. The tool was originally written for a 1.8 TB exFAT drive.

**Can it break my files?**
It only calls `File.SetAttributes`. There is no write access to file contents, and a backup of the previous attributes is created first.

**Why are some entries still hidden after unhide?**
Explorer has its own *“Don’t show hidden files”* setting. Press F5, and if needed enable *View → Show → Hidden items*. Newly created hidden files are still hidden — as expected.

**Why does the app need the drive first?**
By design: scan is disabled until a drive is selected, and unhide is disabled until a scan produced results. This prevents accidentally applying the operation to the wrong disk.

**Do I need admin rights?**
Usually not. If the scan reports access errors on a specific folder, close the app and run it as administrator.

**Where is the backup?**
`%TEMP%\UnhideTool\backup-YYYYMMDD-HHMMSS.txt` — copy it somewhere safe if you plan to keep the drive for long.

## Developer

**AmirHossein Zarei** (A-z-exe) — security enthusiast, bug bounty hunter and Android developer.

| | |
|---|---|
| Version | 2.0.0 (2026-12-07) |
| Language | C# 5.0 |
| Framework | .NET Framework 4.x — WinForms |
| UI languages | فارسی · English · Deutsch |
| Platform | Windows 7–11, x86/x64 |
| License | MIT |

- GitHub: [@A-z-exe](https://github.com/A-z-exe)
- Website: [a-z-exe.github.io](https://a-z-exe.github.io/)
- Telegram: [@A_z_exe](https://t.me/A_z_exe)
- LinkedIn: [AmirHossein Zarei](https://www.linkedin.com/in/amirhossein-zarei-7a401385)

The same information is available inside the app: **F1** (About).

## License

[MIT](LICENSE) © 2026 AmirHossein Zarei (A-z-exe)
