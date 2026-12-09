using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace YummyOrange;

/// <summary>A small window to drop files or a link on, for when the drag gesture is off or not handy.
/// Dropping opens the wheel right there; click a petal.</summary>
internal sealed class DropPad : Window
{
    public event Action<IReadOnlyList<string>>? Dropped;

    /// <summary>Ctrl+V on the pad: use what's on the clipboard.</summary>
    public event Action? Pasted;

    public DropPad()
    {
        Title = "YummyOrange";
        Width = 300;
        Height = 200;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Topmost = true;
        AllowDrop = true;
        Background = Theme.Panel;
        try
        {
            Icon = System.Windows.Media.Imaging.BitmapFrame.Create(
                new Uri("pack://application:,,,/Assets/icon-256.png")
            );
        }
        catch { }
        var dashed = new Rectangle
        {
            Stroke = Theme.Pink,
            StrokeThickness = 2,
            StrokeDashArray = [4, 3],
            RadiusX = 14,
            RadiusY = 14,
            Margin = new Thickness(14),
        };
        var text = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        text.Children.Add(
            new Image
            {
                Source = new System.Windows.Media.Imaging.BitmapImage(
                    new Uri("pack://application:,,,/Assets/icon-256.png")
                ),
                Width = 48,
                Height = 48,
                Margin = new Thickness(0, 0, 0, 8),
            }
        );
        text.Children.Add(
            new TextBlock
            {
                Text = "Drop files or a link here",
                Foreground = Theme.Text,
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Center,
            }
        );
        text.Children.Add(
            new TextBlock
            {
                Text = "or press Ctrl+V to paste",
                Foreground = Theme.SubText,
                FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 0),
            }
        );
        var grid = new Grid();
        grid.Children.Add(dashed);
        grid.Children.Add(text);
        Content = grid;
        KeyDown += (_, e) =>
        {
            if (
                e.Key == System.Windows.Input.Key.V
                && (
                    System.Windows.Input.Keyboard.Modifiers
                    & System.Windows.Input.ModifierKeys.Control
                ) != 0
            )
            {
                e.Handled = true;
                Dispatcher.BeginInvoke(() => Pasted?.Invoke());
            }
        };
        DragOver += (_, e) =>
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        };
        Drop += (_, e) =>
        {
            var items = DropData.Items(e.Data);
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
            if (items.Count > 0)
                Dispatcher.BeginInvoke(() => Dropped?.Invoke(items));
        };
    }
}
