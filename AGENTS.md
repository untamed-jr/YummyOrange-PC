# YummyOrange for PC: the code

A Windows tray app (Windows 10/11, C# / .NET 8, WPF, a little WinForms for the tray icon). Drag files, tap a key,
drop them on a petal of a wheel: Shift converts, Ctrl opens tools, Alt acts. A port of
[YummyOrange for Mac](https://github.com/furqan4545/yummyorange) by Furqan Ali; credit the original wherever the app or
docs introduce themselves.

## Commands

|                     |                                                                                                                                                 |
| ------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| Build everything    | `dotnet build YummyOrange.sln` (the WPF app builds on Linux too, thanks to `EnableWindowsTargeting`)                                            |
| Run the app         | `dotnet run --project src/YummyOrange` (Windows)                                                                                                |
| Tests               | `dotnet test tests/YummyOrange.Core.Tests` (needs `ffmpeg` on PATH); `tests/YummyOrange.Windows.Tests` on Windows only                          |
| Run without the app | `dotnet run --project src/YummyOrange.Cli -- --list f.png`, `--convert jpg f.heic`, `--tool trim --opt start=1 f.mp4`                           |
| Format              | `dotnet tool restore && dotnet csharpier format .` for C# and XAML; `npx prettier@3.10.2 --write .` for Markdown, YAML and JSON. CI checks both |
| Release             | see _Releasing_ below; CI does the building                                                                                                     |

## Projects

| Project                           | What                                                                                                                                  |
| --------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------- |
| `src/YummyOrange.Core`            | The engine, no Windows APIs (net8.0): what the wheels offer and the work itself. Tested on Linux and Windows.                         |
| `src/YummyOrange`                 | The Windows app: tray, gesture, wheel, prompts, results shelf, and `WindowsPlatform` (PDF rendering, HEIC, clipboard).                |
| `src/YummyOrange.Cli`             | `yo`, the command line.                                                                                                               |
| `tests/YummyOrange.Core.Tests`    | xUnit tests; most run real ffmpeg on small generated files.                                                                           |
| `tests/YummyOrange.Windows.Tests` | Tests of `WindowsPlatform` (text recognition, PDF rendering) and `ClipboardInput` against real Windows APIs; CI runs them on Windows. |

## How a drop works

`GestureMonitor` (low-level mouse and keyboard hooks: a key tapped during a drag) → `WheelWindow` (a non-activating
drop target under the pointer; `DropData` reads files or a browser link) → `Registry.For(wheel, items)` lists the petals
→ `JobController` asks the command's `Fields` (`AskWindow`), runs `JobRunner` off the UI thread, fetches a missing
helper with `ToolInstaller` after asking, and shows it all on `ResultsShelf`.

Without a drag: `Hotkey` (Win+Alt+V, `RegisterHotKey`), the tray item or Ctrl+V on the drop pad → `ClipboardInput.Read`
(copied files, a picture saved as PNG under `OutputPaths.ClipboardDir`, a link, or paths via `ClipboardText`) →
`WheelWindow.OpenForClick` at the pointer, on Actions for a picture and Convert otherwise.

A petal is one `Command` in `Commands.cs`: `Applies` (cheap, runs while the wheel opens), optional `Fields`, and `Run`,
which must work from options alone with a default for every key, so `yo` does what the wheel does. Per-file commands get
one item at a time; `Combines` ones get them all.

## Engine files (`src/YummyOrange.Core`)

| File                                     | What                                                                                                                                                                              |
| ---------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Kinds`                                  | what an item is (by extension, or a web link)                                                                                                                                     |
| `Commands`, `JobRunner`, `Options`       | petals, running them, their options and time text                                                                                                                                 |
| `Converter`, `MediaTools`, `Ffmpeg`      | pictures, video and sound through ffmpeg (args as lists, never a shell)                                                                                                           |
| `PdfTools`                               | PDFsharp: pictures to PDF, merge, split, pages, rotate, compress; pages to pictures via `IPlatform`                                                                               |
| `Archives`                               | zip, extract (zip-slip safe)                                                                                                                                                      |
| `Share`                                  | Share for…: Discord / WhatsApp / Email / Instagram 9:16 presets, built on `MediaTools.FitVideoAsync` and `FitImageAsync`                                                          |
| `PictureText`                            | Copy Text: words from pictures and PDF pages through `IPlatform.RecognizeText` (Windows OCR)                                                                                      |
| `ClipboardText`                          | Links and existing file paths in copied text, for the clipboard wheel. `OutputPaths.NewClipboardFile`/`IsFromClipboard` stage pasted pictures and send their results to Downloads |
| `LinkDownload`, `ToolInstaller`, `Tools` | yt-dlp; fetching ffmpeg/yt-dlp with checksum checks; finding and running helpers                                                                                                  |
| `OutputPaths`, `Platform`                | where results go ("name 2.ext", never overwrite); what only the app can do                                                                                                        |

## Rules

- The input is never changed: results are new files next to it (Downloads when that folder can't be written).
- Nothing blocks the UI thread. The OLE `Drop` handler returns at once and does the work afterwards.
- The hooks only look; they never swallow a key or a click.
- Nothing goes online unless the user asked: helper downloads (after a prompt), a dropped link, Check for Updates.
- Helpers are downloaded only from their publishers and must match the published SHA-256.
- Don't upgrade PDFsharp past 6.2.x: 6.3 and later are AGPL; this project is MIT.
- Never commit personal data, keys, signing certificates or fetched binaries (`.gitignore` covers the usual ones).
- Test what you change; a fix comes with a test that fails without it.
- Few words in the app: short labels, no blurbs.

## Releasing (Semantic Versioning)

The version lives in one place: `<Version>` in `Directory.Build.props`. It is Semantic Versioning written without a
zero patch: `MAJOR.MINOR`, plus `.PATCH` only when the patch isn't 0. So 1.0, then 1.0.1 and 1.0.2 for fixes, 1.1 for
new features (back to no patch), 2.0 for breaking changes. Never write 1.0.0 or 1.1.0. Tags are the same with a `v`
(`v1.0`, `v1.0.1`), optionally with `-pre.N`. Comparisons treat a missing patch as 0 (`VersionText`). 1.0 is the first
stable release; the 0.1.x tags were previews.

1. Move the `[Unreleased]` notes in `CHANGELOG.md` under a new `## [X.Y] - YYYY-MM-DD` (or `[X.Y.Z]`) heading and update the links at the bottom.
2. Set `<Version>X.Y</Version>` (or `X.Y.Z`) in `Directory.Build.props`.
   Also set the release badge near the top of `README.md` to the same version (`badge/release-vX.Y-`); the release
   workflow refuses to run until it matches. Badges are plain shields.io text or GitHub's own: GitHub's image proxy
   gives up on live shields.io GitHub badges, which then show as broken images.
3. Commit to `main`, then either click **Actions → Release → Run workflow** (on `main`; it creates the tag), or
   `git tag vX.Y && git push origin vX.Y`.

`.github/workflows/release.yml` checks the version format, that it matches the tag and has changelog notes, runs the tests, builds x64 and
ARM64 downloads (self-contained, and small ones that need .NET), writes `SHA256SUMS.txt`, and publishes the GitHub
release with that version's changelog section as its notes.
