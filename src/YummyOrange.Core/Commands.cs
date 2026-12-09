namespace YummyOrange.Core;

/// <summary>The three wheels: Shift converts, Ctrl opens tools, Alt acts.</summary>
public enum Wheel
{
    Convert,
    Tools,
    Actions,
}

public delegate Task<IReadOnlyList<string>> CommandRun(
    IReadOnlyList<string> inputs,
    ToolOptions options,
    IProgress<double>? progress,
    CancellationToken ct
);

/// <summary>One petal on a wheel.</summary>
public sealed class Command
{
    public required Wheel Wheel { get; init; }

    /// <summary>Stable name for the command line (<c>--convert jpg</c>, <c>--tool trim</c>). For conversions, the new extension.</summary>
    public required string Id { get; init; }

    /// <summary>Petal label. Tools that ask first end with "…".</summary>
    public required string Title { get; init; }

    /// <summary>true: runs once with every file (merge, zip, pictures to one PDF). false: once per file.</summary>
    public bool Combines { get; init; }

    /// <summary>Whether to show this petal for these items. Keep it cheap: it runs while the wheel opens.</summary>
    public required Func<IReadOnlyList<string>, bool> Applies { get; init; }

    /// <summary>Questions to ask before running; the command line uses the defaults.</summary>
    public Func<IReadOnlyList<string>, IReadOnlyList<OptionField>>? Fields { get; init; }

    /// <summary>Works from options alone, with a default for every missing key. Returns the files it wrote.</summary>
    public required CommandRun Run { get; init; }

    /// <summary>For actions that write nothing (copy, float): what to say when done.</summary>
    public string? DoneMessage { get; init; }

    public string PlainTitle => Title.Replace("…", "");
}

public static class Registry
{
    static readonly string[] ConvertOrder =
    [
        "jpg",
        "png",
        "webp",
        "avif",
        "gif",
        "bmp",
        "tiff",
        "ico",
        "pdf",
        "mp4",
        "mov",
        "mkv",
        "webm",
        "avi",
        "wmv",
        "mp3",
        "m4a",
        "wav",
        "flac",
        "ogg",
        "opus",
        "wma",
    ];

    static bool NotLinks(IReadOnlyList<string> items) =>
        items.Count > 0 && items.All(i => !Kinds.IsLink(i));

    static bool Each(IReadOnlyList<string> items, params MediaKind[] kinds) =>
        Kinds.All(items, kinds);

    /// <summary>Whether one item can become <paramref name="id"/> by itself.</summary>
    public static bool CanConvert(string item, string id) =>
        Kinds.Of(item) switch
        {
            MediaKind.Link => LinkDownload.Targets.Contains(id),
            MediaKind.Pdf => id is "png" or "jpg",
            MediaKind.Image or MediaKind.Video or MediaKind.Audio => Converter
                .TargetsFor(item)
                .Contains(id),
            _ => false,
        };

    static async Task<IReadOnlyList<string>> ConvertOne(
        string item,
        string id,
        IProgress<double>? progress,
        CancellationToken ct
    ) =>
        Kinds.Of(item) switch
        {
            MediaKind.Link => await LinkDownload
                .DownloadAsync(item, id, progress, ct)
                .ConfigureAwait(false),
            MediaKind.Pdf => await PdfTools
                .ToImagesAsync(item, id, progress, ct)
                .ConfigureAwait(false),
            _ => [await Converter.ConvertAsync(item, id, progress, ct).ConfigureAwait(false)],
        };

    static IEnumerable<Command> ConvertCommands()
    {
        foreach (var id in ConvertOrder)
        {
            if (id == "pdf")
            {
                yield return new Command
                {
                    Wheel = Wheel.Convert,
                    Id = "pdf",
                    Title = "PDF",
                    Combines = true,
                    Applies = items => Each(items, MediaKind.Image),
                    Run = async (items, _, p, ct) =>
                        [await PdfTools.ImagesToPdfAsync(items, p, ct).ConfigureAwait(false)],
                };
                continue;
            }
            var target = id;
            yield return new Command
            {
                Wheel = Wheel.Convert,
                Id = target,
                Title = Converter.Label(target),
                Applies = items => items.Count > 0 && items.All(i => CanConvert(i, target)),
                Run = (items, _, p, ct) => ConvertOne(items[0], target, p, ct),
            };
        }
        yield return new Command
        {
            Wheel = Wheel.Convert,
            Id = "zip",
            Title = "ZIP",
            Combines = true,
            Applies = NotLinks,
            Run = (items, _, p, ct) =>
                Task.FromResult<IReadOnlyList<string>>([Archives.Zip(items, p, ct)]),
        };
    }

    static CommandRun One(
        Func<string, ToolOptions, IProgress<double>?, CancellationToken, Task<string>> f
    ) => async (items, o, p, ct) => [await f(items[0], o, p, ct).ConfigureAwait(false)];

    static IEnumerable<Command> ToolCommands()
    {
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "compress",
            Title = "Compress",
            Applies = items =>
                items.Count > 0
                && items.All(i =>
                    Kinds.Of(i) is MediaKind.Video or MediaKind.Audio or MediaKind.Pdf
                    || (Kinds.Of(i) == MediaKind.Image && Kinds.Ext(i) != "gif")
                ),
            Run = One((f, _, p, ct) => MediaTools.CompressAsync(f, p, ct)),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "compress-to",
            Title = "Compress to…",
            Applies = items => Each(items, MediaKind.Image, MediaKind.Video, MediaKind.Audio),
            Fields = items =>
                [
                    new OptionField(
                        "size",
                        "Size",
                        MediaTools.DefaultTarget(items[0]),
                        Hint: "for example 10 MB or 500 KB"
                    ),
                ],
            Run = One(
                (f, o, p, ct) =>
                {
                    var size =
                        MediaTools.ParseSize(o.Str("size", MediaTools.DefaultTarget(f)))
                        ?? throw new UserFacingException("Write a size like 10 MB or 500 KB.");
                    return MediaTools.CompressToAsync(f, size, p, ct);
                }
            ),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "share",
            Title = "Share for…",
            Applies = items =>
                Each(items, MediaKind.Image, MediaKind.Video, MediaKind.Audio)
                && Share.For(items).Count > 0,
            Fields = items =>
            {
                var choices = Share.For(items).Select(p => p.Label).ToArray();
                var last = Share.Find(Share.LastId)?.Label;
                return
                [
                    new OptionField(
                        "for",
                        "Share for",
                        choices.Contains(last) ? last! : choices[0],
                        FieldKind.Choice,
                        choices
                    ),
                ];
            },
            Run = One(
                (f, o, p, ct) =>
                {
                    var preset =
                        Share.Find(o.Str("for", Share.LastId))
                        ?? throw new UserFacingException(
                            $"Pick one of: {string.Join(", ", Share.Presets.Select(x => x.Id))}."
                        );
                    Share.LastId = preset.Id;
                    return Share.RunAsync(f, preset, p, ct);
                }
            ),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "resize",
            Title = "Resize…",
            Applies = items => Each(items, MediaKind.Image, MediaKind.Video),
            Fields = _ =>
                [
                    new OptionField(
                        "size",
                        "New size",
                        "50%",
                        Hint: "50%, a width like 1280, or 1920x1080"
                    ),
                ],
            Run = One((f, o, p, ct) => MediaTools.ResizeAsync(f, o.Str("size", "50%"), p, ct)),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "trim",
            Title = "Trim…",
            Applies = items => Each(items, MediaKind.Video, MediaKind.Audio),
            Fields = _ =>
                [
                    new OptionField(
                        "start",
                        "Start",
                        "0:00",
                        FieldKind.Time,
                        Hint: "minutes:seconds"
                    ),
                    new OptionField("end", "End", "", FieldKind.Time, Hint: "empty for the end"),
                    new OptionField(
                        "mode",
                        "How",
                        "Exact",
                        FieldKind.Choice,
                        ["Exact", "Fast (no re-encoding)"]
                    ),
                ],
            Run = One(
                (f, o, p, ct) =>
                {
                    var start =
                        TimeText.Parse(o.Str("start", "0"))
                        ?? throw new UserFacingException("Write the start like 1:30.");
                    var endText = o.Str("end", "");
                    double? end =
                        endText.Length == 0
                            ? null
                            : TimeText.Parse(endText)
                                ?? throw new UserFacingException("Write the end like 2:45.");
                    return MediaTools.TrimAsync(
                        f,
                        start,
                        end,
                        o.Str("mode", "Exact")
                            .StartsWith("Fast", StringComparison.OrdinalIgnoreCase),
                        p,
                        ct
                    );
                }
            ),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "speed",
            Title = "Speed…",
            Applies = items => Each(items, MediaKind.Video, MediaKind.Audio),
            Fields = _ =>
                [
                    new OptionField(
                        "speed",
                        "Speed",
                        "2x",
                        FieldKind.Choice,
                        ["0.25x", "0.5x", "0.75x", "1.25x", "1.5x", "2x", "3x", "4x"]
                    ),
                ],
            Run = One(
                (f, o, p, ct) =>
                {
                    var text = o.Str("speed", "2").TrimEnd('x', 'X', '×');
                    var factor = new ToolOptions { ["v"] = text }.Num("v", double.NaN);
                    if (double.IsNaN(factor))
                        throw new UserFacingException("Write a speed like 2 or 0.5.");
                    return MediaTools.SpeedAsync(f, factor, p, ct);
                }
            ),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "rotate",
            Title = "Rotate",
            Applies = items => Each(items, MediaKind.Image, MediaKind.Video, MediaKind.Pdf),
            Run = One(
                (f, _, p, ct) =>
                    Kinds.Of(f) == MediaKind.Pdf
                        ? Task.FromResult(PdfTools.Rotate(f))
                        : MediaTools.RotateAsync(f, p, ct)
            ),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "grayscale",
            Title = "Black & White",
            Applies = items => Each(items, MediaKind.Image),
            Run = One((f, _, p, ct) => MediaTools.GrayscaleAsync(f, p, ct)),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "mute",
            Title = "Mute",
            Applies = items => Each(items, MediaKind.Video),
            Run = One((f, _, p, ct) => MediaTools.MuteAsync(f, p, ct)),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "snapshot",
            Title = "Snapshot…",
            Applies = items => Each(items, MediaKind.Video),
            Fields = _ =>
                [
                    new OptionField(
                        "at",
                        "At",
                        "",
                        FieldKind.Time,
                        Hint: "minutes:seconds, empty for the middle"
                    ),
                ],
            Run = One(
                (f, o, p, ct) =>
                {
                    var at = o.Str("at", "");
                    return MediaTools.SnapshotAsync(
                        f,
                        at.Length == 0
                            ? null
                            : TimeText.Parse(at)
                                ?? throw new UserFacingException("Write the time like 0:12."),
                        p,
                        ct
                    );
                }
            ),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "normalize",
            Title = "Even Volume",
            Applies = items => Each(items, MediaKind.Audio),
            Run = One((f, _, p, ct) => MediaTools.NormalizeAsync(f, p, ct)),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "merge",
            Title = "Merge",
            Combines = true,
            Applies = items =>
                items.Count >= 2
                && (
                    Each(items, MediaKind.Pdf)
                    || Each(items, MediaKind.Video)
                    || Each(items, MediaKind.Audio)
                ),
            Run = async (items, _, p, ct) =>
                Kinds.Of(items[0]) == MediaKind.Pdf
                    ? [PdfTools.Merge(items)]
                    : [await MediaTools.MergeAsync(items, p, ct).ConfigureAwait(false)],
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "split",
            Title = "Split Pages",
            Applies = items => Each(items, MediaKind.Pdf),
            Run = (items, _, _, _) => Task.FromResult(PdfTools.Split(items[0])),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "pages",
            Title = "Pick Pages…",
            Applies = items => Each(items, MediaKind.Pdf),
            Fields = _ => [new OptionField("pages", "Pages", "1", Hint: "like 1-3, 5, 8-")],
            Run = One(
                (f, o, _, _) => Task.FromResult(PdfTools.ExtractPages(f, o.Str("pages", "1")))
            ),
        };
        yield return new Command
        {
            Wheel = Wheel.Tools,
            Id = "extract",
            Title = "Extract",
            Applies = items => Each(items, MediaKind.Archive),
            Run = One((f, _, _, ct) => Archives.ExtractAsync(f, ct)),
        };
    }

    static IEnumerable<Command> ActionCommands()
    {
        yield return new Command
        {
            Wheel = Wheel.Actions,
            Id = "save",
            Title = "Save",
            Applies = items => items.Count > 0 && items.All(OutputPaths.IsFromClipboard),
            Run = One(
                (f, _, _, _) =>
                {
                    var output = OutputPaths.Next(f, Kinds.Ext(f));
                    File.Copy(f, output);
                    return Task.FromResult(output);
                }
            ),
        };
        yield return new Command
        {
            Wheel = Wheel.Actions,
            Id = "zip",
            Title = "Zip",
            Combines = true,
            Applies = NotLinks,
            Run = (items, _, p, ct) =>
                Task.FromResult<IReadOnlyList<string>>([Archives.Zip(items, p, ct)]),
        };
        yield return new Command
        {
            Wheel = Wheel.Actions,
            Id = "copy-path",
            Title = "Copy Path",
            Combines = true,
            DoneMessage = "Copied",
            Applies = items => items.Count > 0,
            Run = (items, _, _, _) =>
            {
                Platform.Current.CopyText(
                    string.Join(
                        Environment.NewLine,
                        items.Select(i => Kinds.IsLink(i) ? i : Path.GetFullPath(i))
                    )
                );
                return Task.FromResult<IReadOnlyList<string>>([]);
            },
        };
        yield return new Command
        {
            Wheel = Wheel.Actions,
            Id = "copy-image",
            Title = "Copy Picture",
            DoneMessage = "Copied",
            Applies = items => items.Count == 1 && Kinds.Of(items[0]) == MediaKind.Image,
            Run = (items, _, _, _) =>
                Platform.Current.CopyImage(items[0])
                    ? Task.FromResult<IReadOnlyList<string>>([])
                    : throw new UserFacingException("This picture couldn't be copied."),
        };
        yield return new Command
        {
            Wheel = Wheel.Actions,
            Id = "copy-text",
            Title = "Copy Text",
            Combines = true,
            DoneMessage = "Text copied",
            Applies = items => Each(items, MediaKind.Image, MediaKind.Pdf) && items.Count <= 50,
            Run = async (items, _, p, ct) =>
            {
                Platform.Current.CopyText(
                    await PictureText.ReadAsync(items, p, ct).ConfigureAwait(false)
                );
                return [];
            },
        };
        yield return new Command
        {
            Wheel = Wheel.Actions,
            Id = "float",
            Title = "Float",
            Combines = true,
            DoneMessage = "",
            Applies = items => Each(items, MediaKind.Image) && items.Count <= 8,
            Run = (items, _, _, _) =>
            {
                foreach (var i in items)
                    if (!Platform.Current.Float(i))
                        throw new UserFacingException("Floating pictures needs the Windows app.");
                return Task.FromResult<IReadOnlyList<string>>([]);
            },
        };
        yield return new Command
        {
            Wheel = Wheel.Actions,
            Id = "strip",
            Title = "Remove Details",
            Applies = items => Each(items, MediaKind.Image, MediaKind.Video, MediaKind.Audio),
            Run = One((f, _, p, ct) => MediaTools.StripMetadataAsync(f, p, ct)),
        };
    }

    public static IReadOnlyList<Command> All { get; } =
    [.. ConvertCommands(), .. ToolCommands(), .. ActionCommands()];

    public static IReadOnlyList<Command> For(Wheel wheel, IReadOnlyList<string> items) =>
        items.Count == 0 ? [] : All.Where(c => c.Wheel == wheel && SafeApplies(c, items)).ToList();

    static bool SafeApplies(Command c, IReadOnlyList<string> items)
    {
        try
        {
            return c.Applies(items);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Finds a command by id or title, preferring one that applies to the items.</summary>
    public static Command? Find(Wheel wheel, string name, IReadOnlyList<string> items)
    {
        var named = All.Where(c =>
                c.Wheel == wheel
                && (
                    c.Id.Equals(name, StringComparison.OrdinalIgnoreCase)
                    || c.PlainTitle.Equals(name, StringComparison.OrdinalIgnoreCase)
                )
            )
            .ToList();
        return named.FirstOrDefault(c => items.Count == 0 || SafeApplies(c, items))
            ?? named.FirstOrDefault();
    }
}
