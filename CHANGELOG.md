# Changelog

All notable changes to YummyOrange for PC are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html):

- **MAJOR** for changes that break how you use it (a removed petal, a changed `yo` option),
- **MINOR** for new features (a new petal, wheel or tool),
- **PATCH** for fixes.

While the version is 0.x, the app is new and minor versions may still change behaviour.

## [Unreleased]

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

[Unreleased]: https://github.com/untamed-jr/YummyOrange-PC/compare/v0.1.2...HEAD
[0.1.2]: https://github.com/untamed-jr/YummyOrange-PC/compare/v0.1.1...v0.1.2
[0.1.1]: https://github.com/untamed-jr/YummyOrange-PC/compare/v0.1.0...v0.1.1
[0.1.0]: https://github.com/untamed-jr/YummyOrange-PC/releases/tag/v0.1.0
