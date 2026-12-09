<p align="center"><a href="https://github.com/untamed-jr/YummyOrange-PC"><img src="docs/icon-256.png" width="112" alt="YummyOrange for PC"></a></p>
<h1 align="center">YummyOrange for PC</h1>
<p align="center"><b>Drag a file. Tap a key. Drop it on the wheel.</b></p>

<p align="center">
  <a href="https://github.com/untamed-jr/YummyOrange-PC/releases/latest"><img src="https://img.shields.io/badge/release-v1.3-E2669C?logo=github&logoColor=white" alt="Latest release: v1.3"></a>
  <a href="https://github.com/untamed-jr/YummyOrange-PC/actions/workflows/ci.yml"><img src="https://github.com/untamed-jr/YummyOrange-PC/actions/workflows/ci.yml/badge.svg?branch=main" alt="CI status"></a>
  <a href="https://github.com/untamed-jr/YummyOrange-PC/actions/workflows/release.yml"><img src="https://github.com/untamed-jr/YummyOrange-PC/actions/workflows/release.yml/badge.svg" alt="Release build status"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-3DA639?logo=opensourceinitiative&logoColor=white" alt="MIT license"></a>
  <br>
  <a href="#requirements"><img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D4?logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHZpZXdCb3g9JzAgMCAyNCAyNCc%2BPHBhdGggZmlsbD0nI2ZmZicgZD0nTTAgMGgxMS4zNzd2MTEuMzcySDB6bTEyLjYyMyAwSDI0djExLjM3MkgxMi42MjN6TTAgMTIuNjIzaDExLjM3N1YyNEgwem0xMi42MjMgMEgyNFYyNEgxMi42MjN6Jy8%2BPC9zdmc%2B" alt="Windows 10 and 11"></a>
  <a href="#installation"><img src="https://img.shields.io/badge/arch-x64%20%7C%20ARM64-0091BD?logo=arm&logoColor=white" alt="x64 and ARM64"></a>
  <a href="#building-from-source"><img src="https://img.shields.io/badge/built_with-.NET%208%20%C2%B7%20WPF-512BD4?logo=dotnet&logoColor=white" alt="Built with .NET 8 and WPF"></a>
  <br>
  <a href="#versioning"><img src="https://img.shields.io/badge/versioning-SemVer-3F4551?logo=semver&logoColor=white" alt="Semantic Versioning"></a>
  <a href="CHANGELOG.md"><img src="https://img.shields.io/badge/changelog-Keep%20a%20Changelog-E05735?logo=keepachangelog&logoColor=white" alt="Keep a Changelog"></a>
  <a href="https://github.com/belav/csharpier"><img src="https://img.shields.io/badge/code_style-CSharpier-7B3FE4" alt="Code style: CSharpier"></a>
  <a href="https://github.com/prettier/prettier"><img src="https://img.shields.io/badge/code_style-Prettier-F7B93E?logo=prettier&logoColor=black" alt="Code style: Prettier"></a>
  <a href="#contributing"><img src="https://img.shields.io/badge/PRs-welcome-brightgreen?logo=github&logoColor=white" alt="Pull requests welcome"></a>
</p>

<p align="center"><a href="https://github.com/untamed-jr/YummyOrange-PC/releases/latest"><img src="https://img.shields.io/badge/Download_for_Windows-E2669C?style=for-the-badge&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0naHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmcnIHZpZXdCb3g9JzAgMCAyNCAyNCc%2BPHBhdGggZmlsbD0nI2ZmZicgZD0nTTAgMGgxMS4zNzd2MTEuMzcySDB6bTEyLjYyMyAwSDI0djExLjM3MkgxMi42MjN6TTAgMTIuNjIzaDExLjM3N1YyNEgwem0xMi42MjMgMEgyNFYyNEgxMi42MjN6Jy8%2BPC9zdmc%2B" alt="Download for Windows"></a></p>

<p align="center">An unofficial Windows port of <a href="https://github.com/furqan4545/yummyorange"><b>YummyOrange</b></a>, the free Mac app by <a href="https://github.com/furqan4545">Furqan Ali</a>,<br>brought to the PC by <a href="https://github.com/untamed-jr">Razmik Gasparyan</a> (untamed-jr).<br>The idea, the wheel, the name and the icon are theirs. Go give the original a ⭐.</p>

---

YummyOrange for PC is a free, open-source Windows tray app for everyday file jobs. Convert, compress, trim and resize photos, videos, audio and PDFs, copy the text out of a screenshot, or save a video from a link, right where you drag the file. The new file lands next to the original. Everything runs on your PC: no account, no uploads, no subscription.

> I believe in making simple tools freely accessible to humanity without covering them with a paywall subscription.
>
> — Furqan Ali, creator of YummyOrange

## Contents

- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Where files are kept](#where-files-are-kept)
- [Privacy](#privacy)
- [FAQ and troubleshooting](#faq-and-troubleshooting)
- [Building from source](#building-from-source)
- [Contributing](#contributing)
- [Reporting bugs and requesting features](#reporting-bugs-and-requesting-features)
- [Security](#security)
- [Versioning](#versioning)
- [Roadmap](#roadmap)
- [Credits](#credits)
- [License](#license)

## Features

- **One gesture for everything.** Drag files and tap <kbd>Shift</kbd>, <kbd>Ctrl</kbd> or <kbd>Alt</kbd>. A wheel opens around the pointer; drop on a petal.
- **Convert** pictures (including iPhone HEIC), videos, sound and PDF pages to the format you need. Several pictures become one PDF.
- **Tools:** compress, compress to an exact size, resize, trim, change speed, rotate, black & white, mute, snapshot a frame, even out volume, merge, split and pick PDF pages, extract archives.
- **Share for…** Discord, WhatsApp, email or an Instagram Story/Reel in one tap: the right format, under the size limit, with a blurred 9:16 frame for Instagram.
- **Copy Text:** drop a screenshot, a photo of a page or a scanned PDF and the words land on your clipboard. Offline, with Windows' built-in text recognition.
- **Paste instead of drag:** snip with <kbd>Win</kbd>+<kbd>Shift</kbd>+<kbd>S</kbd> or copy files, a link or a path, then press <kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>V</kbd> and the wheel opens for what's on the clipboard.
- **Save from links:** drag a YouTube, X, Instagram, TikTok or Vimeo link out of your browser and save the video or just its sound.
- **Actions:** zip, copy the file path, copy a picture, float a picture above every window, remove hidden details (metadata).
- **Never overwrites.** Results are new files next to the original (`photo.png` → `photo.jpg`, `clip (compressed).mp4`, or `clip 2.mp4` if the name is taken).
- **Results shelf** with progress, Cancel, open, drag the result anywhere, or show it in its folder.
- **Drop pad and Explorer's Send To menu** for when dragging isn't handy.
- **`yo` command line** that does everything the wheel does.
- **x64 and ARM64** builds, self-contained or small.

## Requirements

|                  |                                                                                                                                                                 |
| ---------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Operating system | Windows 10 (version 1809 or later) or Windows 11, x64 or ARM64                                                                                                  |
| Runtime          | None for the standard download. The smaller `-needs-dotnet` download needs the free [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0). |
| Disk             | About 75 MB for the app, plus about 100 MB for ffmpeg the first time you convert media                                                                          |
| Internet         | Only to download the helpers once (after asking), to save a video from a link, or to check for updates                                                          |

## Installation

1. Download the [latest release](https://github.com/untamed-jr/YummyOrange-PC/releases/latest):

   | File                                        | For                                                         |
   | ------------------------------------------- | ----------------------------------------------------------- |
   | `YummyOrange-vX.Y-win-x64.zip`              | Most PCs. Nothing else to install.                          |
   | `YummyOrange-vX.Y-win-x64-needs-dotnet.zip` | Much smaller, needs .NET 8. Includes the `yo` command line. |
   | `…-win-arm64…`                              | Windows on ARM (Surface Pro X, Snapdragon laptops).         |

2. Unzip it to a folder of your choice (for example `C:\Users\you\Apps\YummyOrange`) and run `YummyOrange.exe`.
3. Windows may say _Windows protected your PC_ because the app isn't code-signed yet. Click **More info → Run anyway**.
4. An orange icon appears in the system tray. Right-click it to turn on **Start with Windows** and **Add to Explorer's Send To menu** if you want them.

**Verify the download (optional).** Each release has a `SHA256SUMS.txt`. In PowerShell:

```powershell
Get-FileHash .\YummyOrange-v1.1-win-x64.zip -Algorithm SHA256
```

The hash should match the line for that file.

**Helpers.** The first time you convert a picture, video or sound, YummyOrange asks before downloading [ffmpeg](https://ffmpeg.org) (about 100 MB, once). The first time you save from a link, it asks before downloading [yt-dlp](https://github.com/yt-dlp/yt-dlp). Both come from their publishers and are checked against the SHA-256 checksums they post. If ffmpeg or yt-dlp is already on your PATH, that one is used.

**Updating.** Tray icon → **Check for Updates…**, then download the new zip and replace the old folder. Your settings are kept.

**Uninstalling.** Untick **Start with Windows** and **Send To** in the tray menu, quit, then delete the app's folder. To remove everything, also delete `%APPDATA%\YummyOrange` and `%LOCALAPPDATA%\YummyOrange`.

## Usage

### The wheel

1. Start dragging a file (or several, or a link out of your browser).
2. While you're still holding it, tap <kbd>Shift</kbd>, <kbd>Ctrl</kbd> or <kbd>Alt</kbd>. A wheel opens around the pointer.
3. Drop the file on a petal. Tap another key first to switch wheels, or <kbd>Esc</kbd> to cancel.

The result shows at the top of the screen. Click it to open it, drag it anywhere (even back onto the wheel), or click **Show** to see it in its folder. The original file is never changed.

| Wheel               | Pictures                                                               | Videos                                                                                     | Sound                                                                 | PDFs                                              | Anything                             |
| ------------------- | ---------------------------------------------------------------------- | ------------------------------------------------------------------------------------------ | --------------------------------------------------------------------- | ------------------------------------------------- | ------------------------------------ |
| **Convert** (Shift) | JPG, PNG, WebP, AVIF, GIF, BMP, TIFF, ICO, PDF                         | MP4, MOV, MKV, WebM, AVI, WMV, GIF, MP3, M4A, WAV                                          | MP3, M4A, WAV, FLAC, OGG, Opus, WMA                                   | PNG, JPG (every page)                             | ZIP                                  |
| **Tools** (Ctrl)    | Share for…, Compress, Compress to…, Resize…, Rotate, Black & White     | Share for…, Compress, Compress to…, Resize…, Trim…, Speed…, Rotate, Mute, Snapshot…, Merge | Share for…, Compress, Compress to…, Trim…, Speed…, Even Volume, Merge | Compress, Merge, Split Pages, Pick Pages…, Rotate | Extract (ZIP, TAR, TGZ, GZ, 7Z, RAR) |
| **Actions** (Alt)   | Copy Text, Float, Copy Picture, Remove Details, Save (pasted pictures) | Remove Details                                                                             | Remove Details                                                        | Copy Text                                         | Zip, Copy Path                       |

Petals ending in **…** ask a quick question first, such as the start and end time for Trim.

### Without dragging

- **Clipboard:** press <kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>V</kbd> and the wheel opens at the pointer for whatever you copied. Click a petal.
- **Drop pad:** click the tray icon, drop files on the pad (or press <kbd>Ctrl</kbd>+<kbd>V</kbd> on it), then click a petal.
- **Send To:** turn it on in the tray menu, then right-click any file → _Send to_ → _YummyOrange_.

### Share for Discord, WhatsApp, email or Instagram

Drop a video, picture or sound on **Share for…** (Ctrl) and pick where it's going:

| Pick                          | What you get                                                                                                  |
| ----------------------------- | ------------------------------------------------------------------------------------------------------------- |
| Discord (under 10 MB)         | MP4 or JPG under Discord's free 10 MB limit, as sharp as fits                                                 |
| WhatsApp (under 16 MB)        | 720p MP4 or 2048-pixel JPG, under 16 MB so WhatsApp doesn't squash it further                                 |
| Email (under 15 MB)           | Small enough for Gmail and Outlook once attached                                                              |
| Instagram Story / Reel (9:16) | 1080×1920 MP4 or JPG; anything that isn't tall already sits on a blurred copy of itself instead of black bars |

Sound becomes M4A. An animated GIF becomes an MP4, which is far smaller and plays everywhere. Your last pick is remembered until you quit.

### Copy text from a picture or PDF

Drop a screenshot, a photo of a page or a PDF on **Copy Text** (Alt), then paste anywhere. Several files are read in order, a blank line apart. For a snip there's nothing to save first: press <kbd>Win</kbd>+<kbd>Shift</kbd>+<kbd>S</kbd>, then <kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>V</kbd>, and click **Copy Text**.

### Paste from the clipboard (<kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>V</kbd>)

Copy something, press <kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>V</kbd>, and the wheel opens at the pointer for it. Click a petal (or <kbd>Shift</kbd>, <kbd>Ctrl</kbd>, <kbd>Alt</kbd> to switch wheels, <kbd>Esc</kbd> to close).

| What you copied                                                                                      | What opens                                                                             |
| ---------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| A snip or a copied picture (<kbd>Win</kbd>+<kbd>Shift</kbd>+<kbd>S</kbd>, _Copy image_ in a browser) | **Actions**: Copy Text, Float, Save, Remove Details. Other wheels convert or share it. |
| Files in Explorer (<kbd>Ctrl</kbd>+<kbd>C</kbd>)                                                     | **Convert**, as if you'd dragged them                                                  |
| A video link                                                                                         | **Convert**: MP4, MP3, M4A, WAV                                                        |
| A file path, or several, one per line                                                                | **Convert**, for those files                                                           |

A pasted picture is kept in `%LOCALAPPDATA%\YummyOrange\clipboard` for a day, so results made from it go to your Downloads folder, and **Save** puts the picture itself there. If another app already uses <kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>V</kbd>, YummyOrange tells you; you can still use **Open Wheel for Clipboard** in the tray menu or <kbd>Ctrl</kbd>+<kbd>V</kbd> on the drop pad.

### Save a video from a link

Drag a link out of your browser's address bar or a page, tap <kbd>Shift</kbd>, and drop it on MP4, MP3, M4A or WAV. It's saved to your Downloads folder.

### Tray menu

| Item                                        | What it does                                                                             |
| ------------------------------------------- | ---------------------------------------------------------------------------------------- |
| Open Drop Pad                               | Opens the drop pad (same as clicking the icon)                                           |
| Open Wheel for Clipboard                    | Opens the wheel for what you copied (same as <kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>V</kbd>) |
| Win+Alt+V opens the wheel for the clipboard | Turns the hotkey on or off                                                               |
| Drag + Shift / Ctrl / Alt opens the wheel   | Turns the gesture on or off                                                              |
| Start with Windows                          | Starts YummyOrange when you sign in                                                      |
| Add to Explorer's Send To menu              | Adds _YummyOrange_ to right-click → _Send to_                                            |
| Helpers                                     | Downloads or updates ffmpeg and yt-dlp, or opens their folder                            |
| Check for Updates…                          | Asks GitHub for a newer release                                                          |
| Report a Bug… / Request a Feature…          | Opens a form on GitHub                                                                   |
| About                                       | Version and credits                                                                      |

### Command line

The `-needs-dotnet` download includes `yo`, which does everything the wheel does:

```bat
yo --list photo.heic
yo --convert jpg photo.heic
yo --tool trim --opt start=0:05 --opt end=0:20 clip.mp4
yo --tool compress-to --opt size="10 MB" clip.mp4
yo --tool share --opt for=discord clip.mp4
yo --convert mp4 https://www.youtube.com/watch?v=…
yo --version
```

## Where files are kept

| Path                                   | What                                                                                              |
| -------------------------------------- | ------------------------------------------------------------------------------------------------- |
| Next to the original                   | Results (or your Downloads folder if that folder can't be written to, or the original was pasted) |
| `%APPDATA%\YummyOrange\settings.json`  | Your settings                                                                                     |
| `%LOCALAPPDATA%\YummyOrange\tools`     | ffmpeg and yt-dlp, once downloaded                                                                |
| `%LOCALAPPDATA%\YummyOrange\clipboard` | Pasted pictures, cleared after a day                                                              |
| `%LOCALAPPDATA%\YummyOrange\log.txt`   | Error log, for bug reports                                                                        |

## Privacy

Everything runs on your PC. YummyOrange for PC has no account, no analytics, no telemetry and no uploads. It only goes online to download ffmpeg or yt-dlp (after asking), to save a link you dropped, or when you click **Check for Updates**.

## FAQ and troubleshooting

<details>
<summary><b>Windows says "Windows protected your PC".</b></summary>

The app isn't code-signed yet, so SmartScreen doesn't recognise it. Click **More info → Run anyway**. You can check the download against `SHA256SUMS.txt` first (see [Installation](#installation)).
</details>

<details>
<summary><b>The wheel doesn't open when I tap a key.</b></summary>

- Make sure the tray icon is there and **Drag + Shift / Ctrl / Alt opens the wheel** is ticked in its menu.
- Tap the key _while_ you're still holding the mouse button, after the drag has started.
- Windows doesn't let ordinary apps see input while a program running as administrator is in front. Use the drop pad there instead.

</details>

<details>
<summary><b>Converting says it needs ffmpeg, but the download is blocked.</b></summary>

Download ffmpeg yourself (for example from [gyan.dev](https://www.gyan.dev/ffmpeg/builds/)) and put `ffmpeg.exe` in `%LOCALAPPDATA%\YummyOrange\tools`, next to `YummyOrange.exe`, or anywhere on your PATH. The same works for `yt-dlp.exe`.
</details>

<details>
<summary><b>HEIC photos from my iPhone won't open.</b></summary>

Install **HEIF Image Extensions** from the Microsoft Store (free); Windows uses it to read HEIC.
</details>

<details>
<summary><b>Copy Text says Windows has no text recognition installed.</b></summary>

Windows reads text in the languages installed on your PC. Open **Settings → Time & language → Language & region**, add your language, and make sure its optional features include text recognition (OCR).
</details>

<details>
<summary><b>Where did my file go?</b></summary>

Next to the original. A conversion keeps the name (`photo.png` → `photo.jpg`), a tool adds what it did (`clip (compressed).mp4`), and a number is added if the name is taken (`photo 2.jpg`). Saved links go to Downloads. Click **Show** on the result card to open its folder.
</details>

<details>
<summary><b>Is this the official YummyOrange?</b></summary>

No. It's an independent Windows port of [YummyOrange](https://github.com/furqan4545/yummyorange) by Furqan Ali, made with credit and under the same MIT license. For the Mac app, go to the original repository.
</details>

## Building from source

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and, for the tests, [ffmpeg](https://ffmpeg.org) on your PATH. The app runs on Windows; the engine, `yo` and the engine tests also build and run on Linux and macOS.

```bat
git clone https://github.com/untamed-jr/YummyOrange-PC
cd YummyOrange-PC
dotnet build YummyOrange.sln
dotnet test tests/YummyOrange.Core.Tests
dotnet run --project src/YummyOrange
```

On Windows, also run `dotnet test tests/YummyOrange.Windows.Tests` (text recognition and PDF rendering).

### Project structure

```
src/
  YummyOrange.Core/      The engine: petals, conversions, tools (no Windows APIs)
  YummyOrange/           The Windows app: tray, gesture, wheel, results shelf
  YummyOrange.Cli/       yo, the command line
tests/
  YummyOrange.Core.Tests/     Engine tests (run real ffmpeg on generated files)
  YummyOrange.Windows.Tests/  Tests against real Windows APIs
.github/workflows/       CI (Linux and Windows) and the release build
```

[AGENTS.md](AGENTS.md) explains how the code fits together and the rules it follows.

## Contributing

Contributions are welcome.

1. Open an [issue](https://github.com/untamed-jr/YummyOrange-PC/issues) first for anything bigger than a small fix, so we can agree on the approach.
2. Fork the repository and create a branch from `main`.
3. Make your change with a test that fails without it, and keep `dotnet test` green.
4. Format before you commit (CI checks both):
   - C# and XAML: `dotnet tool restore`, then `dotnet csharpier format .` ([CSharpier](https://csharpier.com), pinned in `.config/dotnet-tools.json`).
   - Markdown, YAML and JSON: `npx prettier@3.10.2 --write .` ([Prettier](https://prettier.io)).
5. Add a line under `## [Unreleased]` in [CHANGELOG.md](CHANGELOG.md).
6. Open a pull request describing what changed and how you tested it.

Please keep the app's spirit: offline, no accounts, nothing uploaded, short labels.

## Reporting bugs and requesting features

- **Bug:** tray icon → **Report a Bug…**, or open a [bug report](https://github.com/untamed-jr/YummyOrange-PC/issues/new?template=bug_report.yml). Say what you dropped, which key you tapped and which petal you chose, and attach `log.txt` if there is one.
- **Idea:** tray icon → **Request a Feature…**, or open a [feature request](https://github.com/untamed-jr/YummyOrange-PC/issues/new?template=feature_request.yml).

Please don't paste private information or personal files into issues; they're public.

## Security

Please don't report security problems in a public issue. Use **Report a vulnerability** on the repository's [Security tab](https://github.com/untamed-jr/YummyOrange-PC/security) so it can be fixed before it's public.

## Versioning

YummyOrange for PC follows [Semantic Versioning](https://semver.org), written without a zero patch:

| Change                            | Example         |
| --------------------------------- | --------------- |
| Bug fixes                         | 1.0 → **1.0.1** |
| New features                      | 1.0.1 → **1.1** |
| Changes that break how you use it | 1.4 → **2.0**   |

Every release is listed in [CHANGELOG.md](CHANGELOG.md) and on the [Releases](https://github.com/untamed-jr/YummyOrange-PC/releases) page.

## Roadmap

Planned, one release at a time:

- [x] Copy Text from pictures and PDFs (1.1)
- [x] Share for…: Discord, WhatsApp, Email and Instagram 9:16 presets (1.2)
- [x] Clipboard and screenshots as input, from a hotkey (1.3)
- [ ] Checksum (SHA-256) action
- [ ] QR codes: make one from a link, read one from a picture
- [ ] Subtitles and transcripts from video and audio, offline

From the Mac app, not here yet: Edit PDF, PDF ↔ Word/PowerPoint/Excel, picture Crop/Annotate/Redact/Remove Background, video editors, and the Clothesline.

Have an idea? [Request a feature](https://github.com/untamed-jr/YummyOrange-PC/issues/new?template=feature_request.yml).

## Credits

- **[Razmik Gasparyan](https://github.com/untamed-jr)** (untamed-jr): the Windows port, YummyOrange for PC.
- **[YummyOrange](https://github.com/furqan4545/yummyorange)** by Furqan Ali / Epoxlab LLC: the original Mac app, its idea, design, name and icon (MIT). This port is a fresh Windows implementation, not an official release, and isn't affiliated with or endorsed by the original author.
- **[ffmpeg](https://ffmpeg.org)** does the picture, video and sound work. **[yt-dlp](https://github.com/yt-dlp/yt-dlp)** saves videos from links. Both are downloaded separately on first use, not bundled.
- **[PDFsharp](https://github.com/empira/PDFsharp)** (MIT) handles PDFs.

## License

YummyOrange for PC is released under the [MIT License](LICENSE). The original YummyOrange is also MIT-licensed; its copyright notice is kept in [LICENSE](LICENSE).
