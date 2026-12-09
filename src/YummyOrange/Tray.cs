using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Forms = System.Windows.Forms;

namespace YummyOrange;

/// <summary>The notification-area icon and its menu (the PC's version of the Mac menu bar).</summary>
internal sealed class Tray : IDisposable
{
    readonly Forms.NotifyIcon icon;
    readonly App app;

    public Tray(App app, Settings settings)
    {
        this.app = app;
        using var stream = typeof(Tray).Assembly.GetManifestResourceStream("YummyOrange.ico");
        icon = new Forms.NotifyIcon
        {
            Icon =
                stream != null
                    ? new System.Drawing.Icon(stream, Forms.SystemInformation.SmallIconSize)
                    : System.Drawing.SystemIcons.Application,
            Text = "YummyOrange",
            Visible = true,
        };
        icon.MouseClick += (_, e) =>
        {
            if (e.Button == Forms.MouseButtons.Left)
                app.ShowDropPad();
        };

        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Open Drop Pad", null, (_, _) => app.ShowDropPad());
        menu.Items.Add(
            new Forms.ToolStripMenuItem(
                $"Open Wheel for Clipboard",
                null,
                (_, _) => app.OpenWheelForClipboard()
            )
            {
                ShortcutKeyDisplayString = Hotkey.Label,
            }
        );
        menu.Items.Add(new Forms.ToolStripSeparator());

        var gesture = new Forms.ToolStripMenuItem("Drag + Shift / Ctrl / Alt opens the wheel")
        {
            Checked = settings.GestureEnabled,
            CheckOnClick = true,
        };
        gesture.CheckedChanged += (_, _) => app.GestureEnabled = gesture.Checked;
        menu.Items.Add(gesture);

        var hotkey = new Forms.ToolStripMenuItem(
            $"{Hotkey.Label} opens the wheel for the clipboard"
        )
        {
            CheckOnClick = true,
        };
        hotkey.CheckedChanged += (_, _) =>
        {
            if (quiet)
                return;
            if (!app.SetClipboardHotkey(hotkey.Checked) && hotkey.Checked)
            {
                SetQuietly(hotkey, false);
                Balloon($"{Hotkey.Label} is taken", $"Another app already uses {Hotkey.Label}.");
            }
        };
        menu.Items.Add(hotkey);

        var startup = new Forms.ToolStripMenuItem("Start with Windows") { CheckOnClick = true };
        startup.CheckedChanged += (_, _) => Try(() => Settings.StartsWithWindows = startup.Checked);
        menu.Items.Add(startup);

        var sendTo = new Forms.ToolStripMenuItem("Add to Explorer's Send To menu")
        {
            CheckOnClick = true,
        };
        sendTo.CheckedChanged += (_, _) => Try(() => Settings.InSendTo = sendTo.Checked);
        menu.Items.Add(sendTo);

        menu.Items.Add(new Forms.ToolStripSeparator());
        var helpers = new Forms.ToolStripMenuItem("Helpers");
        helpers.DropDownItems.Add(
            "Download or update ffmpeg",
            null,
            (_, _) => app.InstallTool("ffmpeg")
        );
        helpers.DropDownItems.Add(
            "Download or update yt-dlp",
            null,
            (_, _) => app.InstallTool("yt-dlp")
        );
        helpers.DropDownItems.Add(
            "Open helpers folder",
            null,
            (_, _) =>
            {
                Directory.CreateDirectory(Core.ExternalTools.ToolsDir);
                Process.Start(
                    new ProcessStartInfo(Core.ExternalTools.ToolsDir) { UseShellExecute = true }
                );
            }
        );
        menu.Items.Add(helpers);
        menu.Items.Add("Check for Updates…", null, async (_, _) => await Updater.CheckAsync());
        menu.Items.Add("Report a Bug…", null, (_, _) => Try(ReportBug));
        menu.Items.Add(
            "Request a Feature…",
            null,
            (_, _) =>
                Try(() =>
                    Process.Start(
                        new ProcessStartInfo(Updater.FeatureRequestPage) { UseShellExecute = true }
                    )
                )
        );
        menu.Items.Add("About YummyOrange for PC", null, (_, _) => new AboutWindow().Show());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Quit", null, (_, _) => app.Quit());

        // Read the live state each time, in case it was changed elsewhere.
        menu.Opening += (_, _) =>
        {
            SetQuietly(startup, Safe(() => Settings.StartsWithWindows));
            SetQuietly(sendTo, Safe(() => Settings.InSendTo));
            SetQuietly(gesture, app.GestureEnabled);
            SetQuietly(hotkey, app.ClipboardHotkeyOn);
        };
        icon.ContextMenuStrip = menu;
    }

    bool quiet;

    void SetQuietly(Forms.ToolStripMenuItem item, bool value)
    {
        quiet = true;
        try
        {
            item.Checked = value;
        }
        finally
        {
            quiet = false;
        }
    }

    void Try(Action action)
    {
        if (quiet)
            return;
        try
        {
            action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "YummyOrange for PC");
        }
    }

    static bool Safe(Func<bool> f)
    {
        try
        {
            return f();
        }
        catch
        {
            return false;
        }
    }

    public void Balloon(string title, string text) =>
        icon.ShowBalloonTip(8000, title, text, Forms.ToolTipIcon.None);

    bool disposed;

    public void Dispose()
    {
        if (disposed)
            return;
        disposed = true;
        icon.Visible = false;
        icon.Dispose();
    }

    /// <summary>Opens the bug form on GitHub, and shows the log file (if any) so it can be attached.</summary>
    static void ReportBug()
    {
        Process.Start(new ProcessStartInfo(Updater.BugReportPage) { UseShellExecute = true });
        if (File.Exists(App.LogPath))
            Process.Start(
                new ProcessStartInfo("explorer.exe", $"/select,\"{App.LogPath}\"")
                {
                    UseShellExecute = true,
                }
            );
    }
}
