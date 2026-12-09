# Changelog

All notable changes to YummyOrange for PC are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html), written without a zero patch
(1.0, not 1.0.0):

- **MAJOR** (2.0) for changes that break how you use it (a removed petal, a changed `yo` option),
- **MINOR** (1.1) for new features (a new petal, wheel or tool),
- **PATCH** (1.0.1, 1.0.2) for bug fixes.

The 0.1.x versions were early previews. 1.0 is the first stable release.

## [Unreleased]

### Changed

- The C# code is formatted with [CSharpier](https://csharpier.com), and Markdown, YAML and JSON files with [Prettier](https://prettier.io). CI checks that both stay that way.

## [1.3] - 2026-12-08

### Added

- **Paste instead of drag:** press <kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>V</kbd> and the wheel opens at the pointer for whatever is on the clipboard: a snip from <kbd>Win</kbd>+<kbd>Shift</kbd>+<kbd>S</kbd> or a copied picture (opens on Actions, so Copy Text is one click), files copied in Explorer, a video link, or file paths. Also in the tray menu as **Open Wheel for Clipboard**, and as <kbd>Ctrl</kbd>+<kbd>V</kbd> on the drop pad. The hotkey can be turned off in the tray menu.
- **Save** on the Actions wheel for pasted pictures: puts the picture in your Downloads folder. Pasted pictures are otherwise kept for a day, and anything made from them goes to Downloads.

## [1.2] - 2026-12-08

### Added

- **Share for…** on the Tools wheel (Ctrl): pick Discord (under 10 MB), WhatsApp (under 16 MB), Email (under 15 MB) or Instagram Story / Reel (9:16), and get a file in the right format and size. Videos become H.264 MP4 and are fitted under the limit, pictures become JPG within a sensible size, sound becomes M4A, and animated GIFs become MP4. Instagram gets a 1080×1920 frame with a blurred fill instead of black bars. The last pick is offered first. On the command line: `yo --tool share --opt for=discord`.

### Fixed

- **Compress to…** could land a few bytes over the size you asked for, because the file's own container wasn't counted. Sizes are now checked after encoding, and a second, tighter try runs if needed.

### Changed

- The README follows the usual layout: badges, contents, features, requirements, installation, usage, FAQ and troubleshooting, building, contributing, security, versioning and roadmap. Its badges no longer break on GitHub.
- The LICENSE file is now recognised by GitHub as MIT.

## [1.1] - 2026-12-03

### Added

- **Copy Text** on the Actions wheel (Alt): drop a screenshot, a photo of a page, or a PDF (scanned or not) and its words land on your clipboard. It uses Windows' built-in text recognition, works offline, reads several files at once in order, and copes with small screenshot text and transparent backgrounds.
- Quick actions such as Copy Text now show a progress card with Cancel when they take more than a moment.

## [1.0] - 2026-12-02

The first stable release of YummyOrange for PC, made by Razmik Gasparyan (untamed-jr) from [YummyOrange](https://github.com/furqan4545/yummyorange), the Mac app by Furqan Ali. It has everything from the 0.1.x previews:

- **The wheel:** drag files and tap **Shift** (Convert), **Ctrl** (Tools) or **Alt** (Actions), then drop on a petal. The drop pad (click the tray icon) and Explorer's **Send To** open the same wheel to click.
- **Convert** pictures (including HEIC and PDF pages), videos, sound, and links to a video or song.
- **Tools:** Compress, Compress to a size, Resize, Trim, Speed, Rotate, Black & White, Mute, Snapshot, Even Volume, Merge, Split and Pick PDF pages, Extract archives.
- **Actions:** Zip, Copy Path, Copy Picture, Float, Remove Details.
- **Report a Bug…** and **Request a Feature…** in the tray, each opening a form on GitHub. Check for Updates, Start with Windows, and the `yo` command-line tool.

New since 0.1.2: **Request a Feature…** in the tray menu, and versions are now shown as 1.0, 1.0.1, 1.1 (no ".0" patch).

## [0.1.2] - 2026-12-02

### Added

- **Report a Bug…** in the tray menu opens a bug report form on GitHub and shows the log file to attach.

### Changed

- The About window now has a Credits section naming Razmik Gasparyan (untamed-jr) as the maker of the Windows version, alongside Furqan Ali as the creator of the original Mac app, and shows "Windows version by Razmik Gasparyan" under the app name.
- The README, LICENSE, release notes and file properties now credit Razmik Gasparyan by name.

## [0.1.1] - 2026-12-01

### Changed

- Credit untamed-jr for the Windows port in the About window, README, LICENSE and release notes.

## [0.1.0] - 2026-12-01

The first Windows version of [YummyOrange](https://github.com/furqan4545/yummyorange), the free Mac app by Furqan Ali.

### Added

- Tray app for Windows 10 and 11. Drag files and tap **Shift** (Convert), **Ctrl** (Tools) or **Alt** (Actions) to open the wheel around the pointer, then drop on a petal.
- Drop pad (click the tray icon) and Explorer **Send To** entry, which open the wheel to click instead of drag.
- Convert pictures to JPG, PNG, WebP, AVIF, GIF, BMP, TIFF, ICO and PDF (several pictures make one PDF). HEIC is read through Windows' HEIF extension.
- Convert videos to MP4, MOV, MKV, WebM, AVI, WMV and GIF, or save their sound as MP3, M4A or WAV. MP4/MOV/MKV with H.264 or HEVC are repackaged without re-encoding.
- Convert sound to MP3, M4A, WAV, FLAC, OGG, Opus and WMA.
- Turn PDF pages into PNG or JPG pictures with Windows' built-in PDF renderer.
- Save a video, or just its sound, from a link dragged out of the browser (yt-dlp), into Downloads.
- Tools: Compress, Compress to a size, Resize, Trim (exact or fast), Speed, Rotate, Black & White, Mute, Snapshot, Even Volume, Merge videos, sounds or PDFs, Split PDF pages, Pick PDF pages, Extract archives (ZIP, TAR, TGZ, GZ, and 7Z/RAR through Windows' tar).
- Actions: Zip, Copy Path, Copy Picture, Float a picture above everything, Remove Details (metadata).
- Results shelf at the top of the screen with progress, cancel, open, drag out and Show in folder.
- ffmpeg and yt-dlp are downloaded on first use, after asking, and checked against their published SHA-256 checksums.
- `yo` command-line tool with the same commands.
- Start with Windows, Check for Updates (on request only), About with credits to the original.
- Engine tests on Linux and Windows, and a release workflow that builds x64 and ARM64 downloads from a SemVer tag.

[Unreleased]: https://github.com/untamed-jr/YummyOrange-PC/compare/v1.3...HEAD
[1.3]: https://github.com/untamed-jr/YummyOrange-PC/compare/v1.2...v1.3
[1.2]: https://github.com/untamed-jr/YummyOrange-PC/compare/v1.1...v1.2
[1.1]: https://github.com/untamed-jr/YummyOrange-PC/compare/v1.0...v1.1
[1.0]: https://github.com/untamed-jr/YummyOrange-PC/compare/v0.1.2...v1.0
[0.1.2]: https://github.com/untamed-jr/YummyOrange-PC/compare/v0.1.1...v0.1.2
[0.1.1]: https://github.com/untamed-jr/YummyOrange-PC/compare/v0.1.0...v0.1.1
[0.1.0]: https://github.com/untamed-jr/YummyOrange-PC/releases/tag/v0.1.0
