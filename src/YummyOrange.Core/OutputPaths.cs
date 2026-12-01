namespace YummyOrange.Core;

/// <summary>Where a result goes: next to the original, with a name that never overwrites anything
/// ("photo.jpg", then "photo 2.jpg"). The original is never touched.</summary>
public static class OutputPaths
{
    /// <summary>The user's Downloads folder: link downloads go here, and so do results for files in folders we can't write to.</summary>
    public static string Downloads
    {
        get
        {
            var env = Environment.GetEnvironmentVariable("YUMMYORANGE_DOWNLOADS");
            if (!string.IsNullOrWhiteSpace(env)) return env;
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var dl = Path.Combine(home, "Downloads");
            return Directory.Exists(dl) ? dl : home;
        }
    }

    /// <summary>A new path next to <paramref name="input"/> with extension <paramref name="ext"/> (no dot) and an optional
    /// label: "clip (trimmed).mp4". Uses Downloads when the input's folder can't be written.</summary>
    public static string Next(string input, string ext, string? label = null)
    {
        var dir = Path.GetDirectoryName(Path.GetFullPath(input));
        if (string.IsNullOrEmpty(dir) || !CanWrite(dir)) dir = Downloads;
        var stem = Path.GetFileNameWithoutExtension(input);
        if (Kinds.Ext(input) is "tgz" or "tbz2" or "txz" && stem.EndsWith(".tar", StringComparison.OrdinalIgnoreCase)) stem = stem[..^4];
        if (label != null) stem += $" ({label})";
        return Unique(dir, stem, ext);
    }

    /// <summary>"name.ext", or "name 2.ext", "name 3.ext"… whichever doesn't exist yet in <paramref name="dir"/>.</summary>
    public static string Unique(string dir, string stem, string ext)
    {
        stem = Sanitize(stem);
        var dot = string.IsNullOrEmpty(ext) ? "" : "." + ext;
        var path = Path.Combine(dir, stem + dot);
        for (var n = 2; File.Exists(path) || Directory.Exists(path); n++)
            path = Path.Combine(dir, $"{stem} {n}{dot}");
        return path;
    }

    public static string Sanitize(string name)
    {
        var bad = Path.GetInvalidFileNameChars().Concat(['<', '>', ':', '"', '/', '\\', '|', '?', '*']).ToHashSet();
        var clean = new string(name.Select(c => bad.Contains(c) || char.IsControl(c) ? '_' : c).ToArray()).Trim().TrimEnd('.');
        return clean.Length == 0 ? "file" : clean.Length > 180 ? clean[..180] : clean;
    }

    static bool CanWrite(string dir)
    {
        try
        {
            if (!Directory.Exists(dir)) return false;
            var probe = Path.Combine(dir, $".yummyorange-{Guid.NewGuid():N}.tmp");
            using (File.Create(probe, 1, FileOptions.DeleteOnClose)) { }
            return true;
        }
        catch { return false; }
    }

    /// <summary>A private scratch folder, removed by the caller.</summary>
    public static string TempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "YummyOrange", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    public static void TryDeleteDir(string dir)
    {
        try { if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true); } catch { }
    }
}
