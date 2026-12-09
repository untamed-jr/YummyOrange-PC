using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using YummyOrange.Core;

namespace YummyOrange;

/// <summary>The wheel: a ring of petals around the cursor. In drag mode it is a drop target that never takes focus
/// (drop a file on a petal); in click mode (Send To, the drop pad) it already holds the files and you click a petal.</summary>
internal sealed class WheelWindow : Window
{
    const double Size = 460,
        Outer = 214,
        Inner = 74,
        Gap = 1.6;
    static readonly Point C = new(Size / 2, Size / 2);

    readonly Canvas canvas = new() { Width = Size, Height = Size };
    readonly List<(Path Shape, TextBlock Label, Command Command)> petals = [];
    readonly TextBlock centerTitle = new()
    {
        FontSize = 17,
        FontWeight = FontWeights.SemiBold,
        Foreground = Theme.White,
        TextAlignment = TextAlignment.Center,
    };
    readonly TextBlock centerInfo = new()
    {
        FontSize = 11,
        Foreground = Theme.White,
        TextAlignment = TextAlignment.Center,
        TextWrapping = TextWrapping.Wrap,
        MaxWidth = Inner * 1.7,
    };
    readonly TextBlock centerHint = new()
    {
        FontSize = 10,
        Foreground = Theme.White,
        Opacity = 0.85,
        TextAlignment = TextAlignment.Center,
    };

    IReadOnlyList<string> items = [];
    bool clickMode;
    int hovered = -1;
    Native.POINT anchor;

    public Wheel Mode { get; private set; } = Wheel.Convert;
    public bool IsOpen => IsVisible;
    public bool InClickMode => IsVisible && clickMode;

    /// <summary>Whether a screen point (physical pixels) is inside the wheel's window.</summary>
    public bool Contains(Native.POINT p) =>
        IsVisible
        && Native.GetWindowRect(Handle, out var r)
        && p.X >= r.Left
        && p.X < r.Right
        && p.Y >= r.Top
        && p.Y < r.Bottom;

    /// <summary>A petal was chosen for these items.</summary>
    public event Action<Command, IReadOnlyList<string>>? Chosen;

    public WheelWindow()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        ShowActivated = false;
        Width = Size;
        Height = Size;
        Title = "YummyOrange";
        AllowDrop = true;
        Content = canvas;

        DragEnter += (_, e) =>
        {
            TakeItems(e.Data);
            OnDragMove(e);
        };
        DragOver += (_, e) => OnDragMove(e);
        DragLeave += (_, _) => SetHover(-1);
        Drop += OnDrop;
        MouseMove += (_, e) =>
        {
            if (clickMode)
                SetHover(HitTest(e.GetPosition(canvas)));
        };
        MouseLeftButtonUp += OnClick;
        KeyDown += OnKeyDown;
        Deactivated += (_, _) =>
        {
            if (clickMode)
                Close2();
        };
        SourceInitialized += (_, _) =>
            Native.MakeToolWindow(new WindowInteropHelper(this).Handle, noActivate: true);
        DpiChanged += (_, _) => Dispatcher.BeginInvoke(() => Native.PlaceAt(Handle, anchor));
    }

    IntPtr Handle => new WindowInteropHelper(this).Handle;

    /// <summary>Opens for a drag in progress, centred on the cursor. The dragged items arrive with DragEnter.</summary>
    public void OpenForDrag(Wheel mode, Native.POINT at)
    {
        var switching = IsVisible && !clickMode;
        clickMode = false;
        Mode = mode;
        if (!switching)
        {
            items = [];
            anchor = at;
        }
        Rebuild();
        if (!switching)
            ShowAt(at, activate: false);
    }

    /// <summary>Opens with the items already known; a click picks the petal.</summary>
    public void OpenForClick(
        IReadOnlyList<string> chosen,
        Native.POINT at,
        Wheel mode = Wheel.Convert
    )
    {
        clickMode = true;
        items = chosen;
        Mode = mode;
        anchor = at;
        Rebuild();
        ShowAt(at, activate: true);
    }

    void ShowAt(Native.POINT at, bool activate)
    {
        if (!IsVisible)
        {
            // Placed while invisible, so it never flashes where Windows first puts it.
            Opacity = 0;
            Show();
        }
        Native.PlaceAt(Handle, at);
        Opacity = 1;
        if (activate)
        {
            // Click mode needs keys (Esc, Shift/Ctrl/Alt) and to close when you click elsewhere.
            var ex = Native.GetWindowLong(Handle, Native.GWL_EXSTYLE) & ~Native.WS_EX_NOACTIVATE;
            Native.SetWindowLong(Handle, Native.GWL_EXSTYLE, ex);
            Activate();
            Native.SetForegroundWindow(Handle);
            Focus();
        }
        else
            Native.MakeToolWindow(Handle, noActivate: true);
    }

    public void SwitchMode(Wheel mode)
    {
        if (Mode == mode || !IsVisible)
            return;
        Mode = mode;
        Rebuild();
    }

    public void Close2()
    {
        SetHover(-1);
        if (IsVisible)
            Hide();
    }

    void TakeItems(IDataObject data)
    {
        var found = DropData.Items(data);
        if (found.Count == 0)
            return;
        if (found.SequenceEqual(items))
            return;
        items = found;
        Rebuild();
    }

    // MARK: drawing

    static string ModeName(Wheel w) =>
        w switch
        {
            Wheel.Convert => "Convert",
            Wheel.Tools => "Tools",
            _ => "Actions",
        };

    void Rebuild()
    {
        canvas.Children.Clear();
        petals.Clear();
        hovered = -1;
        var commands = Registry.For(Mode, items);

        var shadow = new DropShadowEffect
        {
            BlurRadius = 18,
            ShadowDepth = 3,
            Opacity = 0.25,
            Color = Colors.Black,
        };
        var ring = new Canvas
        {
            Width = Size,
            Height = Size,
            Effect = shadow,
        };
        canvas.Children.Add(ring);

        var n = commands.Count;
        for (var i = 0; i < n; i++)
        {
            var span = 360.0 / n;
            var start = -90 + i * span + (n > 1 ? Gap / 2 : 0);
            var end = -90 + (i + 1) * span - (n > 1 ? Gap / 2 : 0);
            var shape = new Path
            {
                Data = n == 1 ? Donut() : Segment(start, end),
                Fill = Theme.Petal,
                Stroke = Theme.PetalEdge,
                StrokeThickness = 1,
            };
            ring.Children.Add(shape);
            var mid = (start + end) / 2 * Math.PI / 180;
            var r = (Outer + Inner) / 2;
            var label = new TextBlock
            {
                Text = commands[i].Title,
                FontSize = commands[i].Wheel == Wheel.Convert ? 15 : 12.5,
                FontWeight =
                    commands[i].Wheel == Wheel.Convert ? FontWeights.Bold : FontWeights.SemiBold,
                Foreground = Theme.PetalText,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Width = Math.Min(96, Math.Max(52, 2 * Math.PI * r / Math.Max(n, 1) - 8)),
                IsHitTestVisible = false,
            };
            label.Measure(
                new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity)
            );
            var pos =
                n == 1
                    ? new Point(C.X, C.Y - r)
                    : new Point(C.X + r * Math.Cos(mid), C.Y + r * Math.Sin(mid));
            Canvas.SetLeft(label, pos.X - label.Width / 2);
            Canvas.SetTop(label, pos.Y - label.DesiredSize.Height / 2);
            canvas.Children.Add(label);
            petals.Add((shape, label, commands[i]));
        }

        var center = new Ellipse
        {
            Width = Inner * 2 - 8,
            Height = Inner * 2 - 8,
            Fill = Theme.CenterFill(),
            Stroke = Theme.White,
            StrokeThickness = 2,
        };
        Canvas.SetLeft(center, C.X - center.Width / 2);
        Canvas.SetTop(center, C.Y - center.Height / 2);
        canvas.Children.Add(center);

        centerTitle.Text = ModeName(Mode);
        centerInfo.Text =
            items.Count == 0 ? "Drop here"
            : n == 0 ? $"Nothing for {Describe(items)}"
            : Describe(items);
        centerHint.Text = clickMode ? "Shift · Ctrl · Alt · Esc" : "Shift · Ctrl · Alt";
        var stack = new StackPanel { Width = Inner * 2 - 16, IsHitTestVisible = clickMode };
        foreach (var t in new[] { centerTitle, centerInfo, centerHint })
        {
            if (t.Parent is Panel p)
                p.Children.Remove(t);
            stack.Children.Add(t);
        }
        centerTitle.Margin = new Thickness(0, 0, 0, 2);
        centerHint.Margin = new Thickness(0, 4, 0, 0);
        stack.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
        Canvas.SetLeft(stack, C.X - stack.Width / 2);
        Canvas.SetTop(stack, C.Y - stack.DesiredSize.Height / 2);
        canvas.Children.Add(stack);
        if (clickMode)
        {
            // Clicking the middle cycles the wheels.
            center.Cursor = Cursors.Hand;
            stack.Cursor = Cursors.Hand;
        }
    }

    static string Describe(IReadOnlyList<string> items)
    {
        if (items.Count == 1)
            return Trim(JobRunner.DisplayName(items[0]), 22);
        return $"{items.Count} items";
    }

    static string Trim(string s, int max) => s.Length <= max ? s : s[..(max - 1)] + "…";

    static Point Polar(double r, double deg) =>
        new(C.X + r * Math.Cos(deg * Math.PI / 180), C.Y + r * Math.Sin(deg * Math.PI / 180));

    static Geometry Segment(double startDeg, double endDeg)
    {
        var large = endDeg - startDeg > 180;
        var fig = new PathFigure { StartPoint = Polar(Inner, startDeg), IsClosed = true };
        fig.Segments.Add(new LineSegment(Polar(Outer, startDeg), true));
        fig.Segments.Add(
            new ArcSegment(
                Polar(Outer, endDeg),
                new System.Windows.Size(Outer, Outer),
                0,
                large,
                SweepDirection.Clockwise,
                true
            )
        );
        fig.Segments.Add(new LineSegment(Polar(Inner, endDeg), true));
        fig.Segments.Add(
            new ArcSegment(
                Polar(Inner, startDeg),
                new System.Windows.Size(Inner, Inner),
                0,
                large,
                SweepDirection.Counterclockwise,
                true
            )
        );
        var g = new PathGeometry([fig]);
        g.Freeze();
        return g;
    }

    static Geometry Donut()
    {
        var g = new CombinedGeometry(
            GeometryCombineMode.Exclude,
            new EllipseGeometry(C, Outer, Outer),
            new EllipseGeometry(C, Inner, Inner)
        );
        g.Freeze();
        return g;
    }

    // MARK: choosing

    int HitTest(Point p)
    {
        var dx = p.X - C.X;
        var dy = p.Y - C.Y;
        var r = Math.Sqrt(dx * dx + dy * dy);
        if (r < Inner || r > Outer + 12 || petals.Count == 0)
            return -1;
        var deg = (Math.Atan2(dy, dx) * 180 / Math.PI + 90 + 360) % 360;
        return Math.Min(petals.Count - 1, (int)(deg / (360.0 / petals.Count)));
    }

    void SetHover(int index)
    {
        if (index == hovered)
            return;
        if (hovered >= 0 && hovered < petals.Count)
        {
            petals[hovered].Shape.Fill = Theme.Petal;
            petals[hovered].Label.Foreground = Theme.PetalText;
        }
        hovered = index;
        if (hovered >= 0)
        {
            petals[hovered].Shape.Fill = Theme.Pink;
            petals[hovered].Label.Foreground = Theme.White;
        }
    }

    void OnDragMove(DragEventArgs e)
    {
        var i = HitTest(e.GetPosition(canvas));
        SetHover(i);
        // Copy, never Move: the app that started the drag must keep its file.
        e.Effects =
            i >= 0 && (e.AllowedEffects & DragDropEffects.Copy) != 0 ? DragDropEffects.Copy
            : i >= 0 ? e.AllowedEffects & (DragDropEffects.Link | DragDropEffects.Copy)
            : DragDropEffects.None;
        e.Handled = true;
    }

    void OnDrop(object sender, DragEventArgs e)
    {
        var dropped = DropData.Items(e.Data);
        if (dropped.Count > 0 && !dropped.SequenceEqual(items))
        {
            items = dropped;
            Rebuild();
        }
        var i = HitTest(e.GetPosition(canvas));
        var chosen = i >= 0 && i < petals.Count ? petals[i].Command : null;
        var forItems = items;
        e.Effects = chosen != null ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
        Close2();
        // The app that started the drag waits for Drop to return: do the work afterwards.
        if (chosen != null)
            Dispatcher.BeginInvoke(() => Chosen?.Invoke(chosen, forItems));
    }

    void OnClick(object sender, MouseButtonEventArgs e)
    {
        if (!clickMode)
            return;
        var p = e.GetPosition(canvas);
        var dx = p.X - C.X;
        var dy = p.Y - C.Y;
        if (Math.Sqrt(dx * dx + dy * dy) < Inner)
        {
            SwitchMode(
                Mode switch
                {
                    Wheel.Convert => Wheel.Tools,
                    Wheel.Tools => Wheel.Actions,
                    _ => Wheel.Convert,
                }
            );
            return;
        }
        var i = HitTest(p);
        if (i < 0)
        {
            Close2();
            return;
        }
        var chosen = petals[i].Command;
        var forItems = items;
        Close2();
        Dispatcher.BeginInvoke(() => Chosen?.Invoke(chosen, forItems));
    }

    void OnKeyDown(object sender, KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        switch (key)
        {
            case Key.Escape:
                Close2();
                break;
            case Key.LeftShift or Key.RightShift:
                SwitchMode(Wheel.Convert);
                break;
            case Key.LeftCtrl or Key.RightCtrl:
                SwitchMode(Wheel.Tools);
                break;
            case Key.LeftAlt or Key.RightAlt:
                SwitchMode(Wheel.Actions);
                break;
            case Key.Tab:
                SwitchMode(
                    Mode switch
                    {
                        Wheel.Convert => Wheel.Tools,
                        Wheel.Tools => Wheel.Actions,
                        _ => Wheel.Convert,
                    }
                );
                break;
            default:
                return;
        }
        e.Handled = true;
    }
}

/// <summary>Reads what was dropped: files and folders, or a web link dragged out of a browser.</summary>
internal static class DropData
{
    public static IReadOnlyList<string> Items(IDataObject data)
    {
        try
        {
            if (
                data.GetDataPresent(DataFormats.FileDrop)
                && data.GetData(DataFormats.FileDrop) is string[] files
                && files.Length > 0
            )
            {
                // A dragged Internet shortcut (.url) means the link inside it.
                if (
                    files.Length == 1
                    && files[0].EndsWith(".url", StringComparison.OrdinalIgnoreCase)
                    && System.IO.File.Exists(files[0])
                    && Kinds.LinkFromText(System.IO.File.ReadAllText(files[0])) is string inner
                )
                    return [inner];
                return files;
            }
            foreach (
                var format in new[]
                {
                    "UniformResourceLocatorW",
                    "UniformResourceLocator",
                    "text/x-moz-url",
                    DataFormats.UnicodeText,
                    DataFormats.Text,
                }
            )
            {
                if (!data.GetDataPresent(format))
                    continue;
                var value = data.GetData(format);
                var text = value switch
                {
                    string s => s,
                    System.IO.MemoryStream ms => format.EndsWith("W") || format == "text/x-moz-url"
                        ? System.Text.Encoding.Unicode.GetString(ms.ToArray())
                        : System.Text.Encoding.Default.GetString(ms.ToArray()),
                    _ => null,
                };
                if (Kinds.LinkFromText(text?.TrimEnd('\0')) is string link)
                    return [link];
            }
        }
        catch { }
        return [];
    }
}
