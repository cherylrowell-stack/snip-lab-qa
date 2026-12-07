using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static partial class SnipLabRegression
{
    [DllImport("user32.dll")]
    private static extern int GetGuiResources(IntPtr process, int flags);

    private static void TestEditorStartup()
    {
        using (var editor = new Editor())
        {
            var layout = (TableLayoutPanel)editor.Controls[0];
            var toolbar = (ToolStrip)layout.GetControlFromPosition(0, 0);
            Require(toolbar.Items[0].Text == "New snip" && toolbar.Items[0].Enabled,
                "Capture is unavailable at startup");
            foreach (ToolStripItem item in toolbar.Items)
                if (item.Text == "Copy image" || item.Text == "Save image")
                    Require(!item.Enabled, "Image output is enabled before a capture");
        }
    }

    private static void TestUnicodeFiles()
    {
        string directory = Path.Combine(Path.GetTempPath(), "Snip QA café 日本語 " + Guid.NewGuid());
        Directory.CreateDirectory(directory);
        try
        {
            using (SnipCanvas canvas = MakeCanvas())
            {
                Mark(canvas, MarkKind.Redact, new Point(26, 26), new Point(46, 41));
                foreach (string extension in new[] { ".png", ".jpg", ".jpeg" })
                {
                    string path = Path.Combine(directory, "evidence résumé" + extension);
                    using (Bitmap output = canvas.Export())
                        output.Save(path, extension == ".png" ? ImageFormat.Png : ImageFormat.Jpeg);
                    using (var decoded = new Bitmap(path))
                    {
                        Require(decoded.Size == new Size(200, 120), "Unicode filename damaged the image");
                        Require(decoded.GetPixel(40, 35).R < 8, "Redaction interior was lost");
                        foreach (int id in decoded.PropertyIdList)
                            Require(id != 0x8825 && id != 0x010F && id != 0x0110 &&
                                id != 0x013B && id != 0x9286,
                                "Export contains location, camera, author or user comment metadata");
                    }
                    // Explicitly overwrite the file and reopen to catch sharing/handle regressions.
                    using (Bitmap output = canvas.Export())
                        output.Save(path, extension == ".png" ? ImageFormat.Png : ImageFormat.Jpeg);
                    using (var reopened = new Bitmap(path))
                        Require(reopened.Width == 200, "Overwrite did not preserve the image");
                }
            }
        }
        finally
        {
            foreach (string file in Directory.GetFiles(directory)) File.Delete(file);
            Directory.Delete(directory);
        }
    }

    private static void ExerciseLargeImage()
    {
        using (var canvas = new SnipCanvas { Size = new Size(960, 600) })
        {
            var image = new Bitmap(3840, 2160);
            using (Graphics graphics = Graphics.FromImage(image)) graphics.Clear(Color.White);
            canvas.SetImage(image);
            Mark(canvas, MarkKind.Redact, new Point(100, 100), new Point(200, 200));
            Wheel(canvas, new Point(450, 300), 240);
            Drag(canvas, MouseButtons.Middle, new Point(450, 300), new Point(480, 310));
            using (Bitmap output = canvas.Export())
            using (var stream = new MemoryStream())
            {
                output.Save(stream, ImageFormat.Png);
                Require(output.Size == new Size(3840, 2160), "4K export lost resolution");
            }
        }
    }

    private static void TestPerformance()
    {
        var watch = Stopwatch.StartNew();
        for (int i = 0; i < 10; i++) ExerciseLargeImage();
        watch.Stop();
        Console.WriteLine("METRIC 10 full 4K edit/export cycles elapsed_ms=" + watch.ElapsedMilliseconds);
        Require(watch.Elapsed < TimeSpan.FromSeconds(60), "Ten 4K cycles exceeded the 60-second hang guard");
    }

    private static void TestResources()
    {
        // Warm up drawing, codecs and native control allocation before taking a baseline.
        ExerciseLargeImage();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        using (Process process = Process.GetCurrentProcess())
        {
            int beforeGdi = GetGuiResources(process.Handle, 0);
            int beforeUser = GetGuiResources(process.Handle, 1);
            for (int i = 0; i < 100; i++)
            {
                using (SnipCanvas canvas = MakeCanvas())
                {
                    Mark(canvas, MarkKind.Redact, new Point(26, 26), new Point(46, 41));
                    canvas.SetImage(MakeImage());
                    using (Bitmap image = canvas.Export()) Require(image.Width == 200, "Invalid replacement");
                }
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            int gdiGrowth = GetGuiResources(process.Handle, 0) - beforeGdi;
            int userGrowth = GetGuiResources(process.Handle, 1) - beforeUser;
            Console.WriteLine("METRIC 100 cycles gdi_growth=" + gdiGrowth + " user_growth=" + userGrowth);
            Require(gdiGrowth <= 10 && userGrowth <= 10, "Native GUI handles grew after disposal");
        }
    }

    private static void TestAccessibleLabels()
    {
        using (var editor = new Editor())
        {
            var layout = (TableLayoutPanel)editor.Controls[0];
            foreach (int row in new[] { 0, 1 })
            {
                var toolbar = (ToolStrip)layout.GetControlFromPosition(0, row);
                foreach (ToolStripItem item in toolbar.Items)
                {
                    if (item is ToolStripSeparator) continue;
                    Require(!String.IsNullOrWhiteSpace(item.AccessibilityObject.Name),
                        "Toolbar action has no accessible name");
                }
            }
        }
    }
}
