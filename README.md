<p align="center"><a href="https://github.com/untamed-jr/YummyOrange-PC"><img src="docs/icon-256.png" width="112" alt="YummyOrange for PC"></a></p>
<h1 align="center">YummyOrange for PC</h1>
<p align="center"><b>Drag a file. Tap a key. Drop it on the wheel.</b></p>
<p align="center"><a href="https://github.com/untamed-jr/YummyOrange-PC/releases/latest"><img src="https://img.shields.io/badge/Download_for_Windows-E2669C?style=for-the-badge&logo=windows&logoColor=white" alt="Download for Windows"></a></p>
<p align="center">An unofficial Windows port of <a href="https://github.com/furqan4545/yummyorange"><b>YummyOrange</b></a>, the free Mac app by <a href="https://github.com/furqan4545">Furqan Ali</a>,<br>brought to the PC by <a href="https://github.com/untamed-jr">Razmik Gasparyan</a> (untamed-jr).<br>The idea, the wheel, the name and the icon are theirs. Go give the original a ⭐.</p>

**What it does.** Convert, compress, trim and resize photos, videos, audio and PDFs, or save a video from a link, right where you drag it. The new file lands next to the original. It all runs on your PC: no account, no uploads.

**Why.** YummyOrange's creator was tired of opening an app, or worse, a website, every time they needed a JPG instead of a HEIC, a smaller PDF, or the sound out of a video. The same is true on Windows, so here it is for the PC.

**The mission** (from the original, and kept here)

> I believe in making simple tools freely accessible to humanity without covering them with a paywall subscription.
>
> — Furqan Ali, creator of YummyOrange

<h3 align="center"><kbd>Shift</kbd> Convert &nbsp;·&nbsp; <kbd>Ctrl</kbd> Tools &nbsp;·&nbsp; <kbd>Alt</kbd> Actions</h3>

## How it works

1. Start dragging a file (or several, or a video link out of your browser).
2. While you're still holding it, tap **Shift**, **Ctrl** or **Alt**. A wheel opens around the pointer.
3. Drop the file on a petal. Tap another key first to switch wheels.

The result shows at the top of the screen. Click it to open it, drag it anywhere (even back onto the wheel), or click **Show** to see it in its folder. The original file is never changed.

No drag handy? Click the tray icon for the **drop pad**, or turn on **Send To** in the tray menu and right-click any file → *Send to* → *YummyOrange*. Both open the wheel to click instead.

| Wheel | Pictures | Videos | Sound | PDFs | Anything |
|---|---|---|---|---|---|
| **Convert** (Shift) | JPG, PNG, WebP, AVIF, GIF, BMP, TIFF, ICO, PDF | MP4, MOV, MKV, WebM, AVI, WMV, GIF, MP3, M4A, WAV | MP3, M4A, WAV, FLAC, OGG, Opus, WMA | PNG, JPG (every page) | ZIP |
| **Tools** (Ctrl) | Compress, Compress to…, Resize…, Rotate, Black & White | Compress, Compress to…, Resize…, Trim…, Speed…, Rotate, Mute, Snapshot…, Merge | Compress, Compress to…, Trim…, Speed…, Even Volume, Merge | Compress, Merge, Split Pages, Pick Pages…, Rotate | Extract (ZIP, TAR, TGZ, GZ, 7Z, RAR) |
| **Actions** (Alt) | Copy Text, Float, Copy Picture, Remove Details | Remove Details | Remove Details | Copy Text | Zip, Copy Path |

**Copy the text out of anything.** Drop a screenshot, a photo of a page or a scanned PDF on **Copy Text** (Alt) and the words are on your clipboard, ready to paste. It uses Windows' own text recognition, so it works offline and nothing is uploaded.

**Save a video from a link.** Drag a YouTube, X, Instagram, TikTok, Vimeo… link out of your browser, tap Shift, and drop it on MP4, MP3, M4A or WAV. It lands in Downloads.

## Download

Get the [latest release](https://github.com/untamed-jr/YummyOrange-PC/releases/latest) for Windows 10 or 11:

- **`YummyOrange-vX.Y.Z-win-x64.zip`**: unzip and run `YummyOrange.exe`. Nothing else to install.
- **`…-needs-dotnet.zip`**: much smaller, needs the free [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0). Includes the `yo` command-line tool.
- **`arm64`** versions are for Windows on ARM.

The app isn't code-signed yet, so Windows SmartScreen may say *Windows protected your PC*. Click **More info → Run anyway**. You can check each download against `SHA256SUMS.txt` in the release.

The first time you convert a picture, video or sound, YummyOrange asks before downloading [ffmpeg](https://ffmpeg.org) (about 100 MB, once). The first time you save from a link, it asks before downloading [yt-dlp](https://github.com/yt-dlp/yt-dlp). Both are checked against the checksums their publishers post and kept in `%LOCALAPPDATA%\YummyOrange\tools`. If ffmpeg is already on your PATH, that one is used.

## Privacy

Everything runs on your PC. YummyOrange for PC has no account, no analytics and no uploads. It only goes online to download ffmpeg or yt-dlp (after asking), to save a link you dropped, or when you click **Check for Updates**.

## Found a bug? Have an idea?

- Tray icon → **Report a Bug…** opens a [bug report](https://github.com/untamed-jr/YummyOrange-PC/issues/new?template=bug_report.yml) and shows the log file you can attach. Say what you dropped, which key you tapped and which petal you chose.
- Tray icon → **Request a Feature…** opens a [feature request](https://github.com/untamed-jr/YummyOrange-PC/issues/new?template=feature_request.yml): a new format, petal, tool, or anything that would make it better.

## Command line

`yo` does everything the wheel does:

```bat
yo --list photo.heic
yo --convert jpg photo.heic
yo --tool trim --opt start=0:05 --opt end=0:20 clip.mp4
yo --tool compress-to --opt size="10 MB" clip.mp4
yo --convert mp4 https://www.youtube.com/watch?v=…
```

## Build

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). The Windows app builds on Windows (or anywhere, for checking). The engine, `yo` and the tests also run on Linux and macOS, with ffmpeg installed.

```bat
git clone https://github.com/untamed-jr/YummyOrange-PC && cd YummyOrange-PC
dotnet test tests/YummyOrange.Core.Tests
dotnet run --project src/YummyOrange
```

[AGENTS.md](AGENTS.md) describes the code. [CHANGELOG.md](CHANGELOG.md) lists each release. Versions follow [Semantic Versioning](https://semver.org).

## Credits

- **[Razmik Gasparyan](https://github.com/untamed-jr)** (untamed-jr): the Windows port, YummyOrange for PC.
- **[YummyOrange](https://github.com/furqan4545/yummyorange)** by Furqan Ali / Epoxlab LLC: the original Mac app, its idea, design, name and icon (MIT). This port is a fresh Windows implementation, not an official release, and isn't affiliated with or endorsed by the original author.
- **[ffmpeg](https://ffmpeg.org)** does the picture, video and sound work. **[yt-dlp](https://github.com/yt-dlp/yt-dlp)** saves videos from links. Both are downloaded separately on first use, not bundled.
- **[PDFsharp](https://github.com/empira/PDFsharp)** (MIT) handles PDFs.

## What's not here yet

The Mac app does more: Edit PDF, PDF↔Word/PowerPoint/Excel, image Crop/Annotate/Redact/Add Background, video editors, and the Clothesline. Those may come to the PC in later versions.

[MIT](LICENSE).
