using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace YummyOrange;

/// <summary>Checks GitHub for a newer release, only when you ask (tray menu → Check for Updates). No other calls home.</summary>
internal static class Updater
{
    public const string Repo = "untamed-jr/YummyOrange-PC";
    public static string BugReportPage => $"https://github.com/{Repo}/issues/new?template=bug_report.yml&version={Current}";
    public static string ReleasesPage => $"https://github.com/{Repo}/releases/latest";

    public static Version Current
    {
        get
        {
            var info = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0";
            return ParseVersion(info) ?? new Version(0, 0, 0);
        }
    }

    /// <summary>Reads "v1.2.3", "1.2.3-beta.1+abc" as 1.2.3 (pre-release tags are ignored for the comparison).</summary>
    public static Version? ParseVersion(string tag)
    {
        var core = tag.Trim().TrimStart('v', 'V').Split('+')[0].Split('-')[0];
        return Version.TryParse(core, out var v) ? new Version(v.Major, v.Minor, Math.Max(0, v.Build)) : null;
    }

    public static async Task CheckAsync()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("YummyOrange-PC", Current.ToString()));
            http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            using var resp = await http.GetAsync($"https://api.github.com/repos/{Repo}/releases/latest");
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                MessageBox.Show("There are no releases yet.", "YummyOrange for PC");
                return;
            }
            resp.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var tag = json.RootElement.GetProperty("tag_name").GetString() ?? "";
            var url = json.RootElement.TryGetProperty("html_url", out var u) ? u.GetString() : ReleasesPage;
            var latest = ParseVersion(tag);
            if (latest != null && latest > Current)
            {
                if (MessageBox.Show($"YummyOrange for PC {tag} is out (you have {Current}).\n\nOpen the download page?",
                        "Update available", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                    Process.Start(new ProcessStartInfo(url ?? ReleasesPage) { UseShellExecute = true });
            }
            else MessageBox.Show($"You have the latest version ({Current}).", "YummyOrange for PC");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Couldn't check for updates: {ex.Message}", "YummyOrange for PC");
        }
    }
}
