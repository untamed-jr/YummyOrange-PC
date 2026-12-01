using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using YummyOrange.Core;
using WinPdf = Windows.Data.Pdf;

namespace YummyOrange;

/// <summary>What only Windows can do for the engine: render PDF pages (Windows.Data.Pdf, built in), read pictures through
/// the system's codecs (HEIC with the free HEIF extension), the clipboard, and floating windows.</summary>
internal sealed class WindowsPlatform : IPlatform
{
    public Task<IReadOnlyList<string>>? RenderPdf(string pdf, string format, double scale, string outDir, IProgress<double>? progress, CancellationToken ct) =>
        RenderPdfAsync(pdf, format, scale, outDir, progress, ct);

    static async Task<IReadOnlyList<string>> RenderPdfAsync(string pdf, string format, double scale, string outDir, IProgress<double>? progress, CancellationToken ct)
    {
        WinPdf.PdfDocument doc;
        try
        {
            var file = await Windows.Storage.StorageFile.GetFileFromPathAsync(Path.GetFullPath(pdf));
            doc = await WinPdf.PdfDocument.LoadFromFileAsync(file);
        }
        catch (Exception ex) when (ex.HResult == unchecked((int)0x8007052B)) // wrong password
        { throw new UserFacingException($"{Path.GetFileName(pdf)} is locked with a password."); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        { throw new UserFacingException($"{Path.GetFileName(pdf)} couldn't be read as a PDF."); }

        var pages = new List<string>();
        var count = (int)doc.PageCount;
        for (uint i = 0; i < doc.PageCount; i++)
        {
            ct.ThrowIfCancellationRequested();
            using var page = doc.GetPage(i);
            var options = new WinPdf.PdfPageRenderOptions
            {
                DestinationWidth = (uint)Math.Max(1, Math.Round(page.Size.Width * scale)),
                DestinationHeight = (uint)Math.Max(1, Math.Round(page.Size.Height * scale)),
                BackgroundColor = Windows.UI.Color.FromArgb(255, 255, 255, 255),
                BitmapEncoderId = format == "jpg" ? Windows.Graphics.Imaging.BitmapEncoder.JpegEncoderId : Windows.Graphics.Imaging.BitmapEncoder.PngEncoderId,
            };
            var path = Path.Combine(outDir, $"page{i + 1:D5}.{format}");
            await using (var fs = File.Create(path))
            using (var stream = fs.AsRandomAccessStream())
                await page.RenderToStreamAsync(stream, options);
            pages.Add(path);
            progress?.Report((i + 1.0) / count);
        }
        return pages;
    }

    public Task<string?> DecodeImageToPng(string image, string outDir, CancellationToken ct)
    {
        var done = new TaskCompletionSource<string?>();
        // Some system codecs only work on an STA thread.
        var thread = new Thread(() =>
        {
            try
            {
                using var input = File.OpenRead(image);
                var decoder = BitmapDecoder.Create(input, BitmapCreateOptions.PreservePixelFormat | BitmapCreateOptions.IgnoreColorProfile, BitmapCacheOption.OnLoad);
                BitmapSource frame = decoder.Frames[0];
                frame = Upright(frame);
                var output = Path.Combine(outDir, "decoded.png");
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(frame));
                using (var fs = File.Create(output)) encoder.Save(fs);
                done.TrySetResult(output);
            }
            catch { done.TrySetResult(null); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        return done.Task;
    }

    /// <summary>Applies the EXIF orientation phones store, so the picture comes out the right way up.</summary>
    static BitmapSource Upright(BitmapSource frame)
    {
        ushort orientation = 1;
        try
        {
            if (frame.Metadata is BitmapMetadata meta && meta.GetQuery("System.Photo.Orientation") is ushort o) orientation = o;
        }
        catch { }
        Transform? t = orientation switch
        {
            2 => new ScaleTransform(-1, 1),
            3 => new RotateTransform(180),
            4 => new ScaleTransform(1, -1),
            5 => new TransformGroup { Children = { new RotateTransform(90), new ScaleTransform(-1, 1) } },
            6 => new RotateTransform(90),
            7 => new TransformGroup { Children = { new RotateTransform(270), new ScaleTransform(-1, 1) } },
            8 => new RotateTransform(270),
            _ => null,
        };
        if (t == null) return frame;
        var result = new TransformedBitmap(frame, t);
        result.Freeze();
        return result;
    }

    public void CopyText(string text) => Application.Current.Dispatcher.Invoke(() => Clipboard.SetText(text));

    public bool CopyImage(string image) => Application.Current.Dispatcher.Invoke(() =>
    {
        try
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.UriSource = new Uri(image);
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();
            var data = new DataObject();
            data.SetImage(bmp);
            data.SetFileDropList(new System.Collections.Specialized.StringCollection { image });
            Clipboard.SetDataObject(data, copy: true);
            return true;
        }
        catch { return false; }
    });

    public bool Float(string image) => Application.Current.Dispatcher.Invoke(() =>
    {
        try { new FloatWindow(image).Show(); return true; }
        catch { return false; }
    });
}
