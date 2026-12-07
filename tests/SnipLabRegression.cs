using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static partial class SnipLabRegression
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;

    [STAThread]
    private static int Main(string[] args)
    {
        int failures = 0;
        if (Array.IndexOf(args, "--smoke") >= 0)
        {
            failures += Run("Editor opens with correct initial action states", TestEditorStartup);
            failures += Run("Arrow, box and numbered steps render", TestAnnotations);
            failures += Run("Redaction survives PNG round-trip at full resolution", TestRedaction);
            failures += Run("PNG and JPEG retain the full capture at original resolution", TestExportFormats);
            return failures == 0 ? 0 : 1;
        }
        failures += Run("Geometry normalizes all four drag directions", TestGeometry);
        failures += Run("Arrow, box and numbered steps render", TestAnnotations);
        failures += Run("Redaction survives PNG round-trip at full resolution", TestRedaction);
        failures += Run("Undo and a new capture clear prior marks", TestReset);
        failures += Run("PNG disk save recovers after a locked destination", TestDiskRecovery);
        failures += Run("Twenty successive image replacements and exports", TestRepeatedExports);
        failures += Run("Zero-size marks and empty undo remain safe", TestEmptyMarks);
        if (typeof(SnipCanvas).GetMethod("ResetView", Instance) != null)
        {
            failures += Run("Wheel zoom preserves the pointer anchor and respects limits", TestZoom);
            failures += Run("Scrolling the empty margin leaves the snip view unchanged", TestWheelOutsideSnip);
            failures += Run("Hand and middle-button pan, Fit, and new image reset", TestPanAndFit);
            failures += Run("Line maps through zoom and pan and can be undone", TestLine);
            failures += Run("PNG and JPEG retain the full capture at original resolution", TestExportFormats);
            failures += Run("Slack rejects malformed credentials before upload", TestSlackValidation);
        }
        if (Array.IndexOf(args, "--clipboard") >= 0)
            failures += Run("Copy Image preserves pixels on the Windows clipboard", TestClipboard);
        if (Array.IndexOf(args, "--nonfunctional") >= 0)
        {
            failures += Run("Unicode paths preserve PNG and JPEG pixels and metadata", TestUnicodeFiles);
            failures += Run("Repeated 4K editing stays responsive", TestPerformance);
            failures += Run("Repeated capture disposal bounds resource growth", TestResources);
            failures += Run("Editor action controls expose readable accessibility labels", TestAccessibleLabels);
        }
        return failures == 0 ? 0 : 1;
    }

    private static int Run(string name, Action test)
    {
        try
        {
            test();
            Console.WriteLine("PASS " + name);
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine("FAIL " + name + ": " + error.GetBaseException().Message);
            return 1;
        }
    }

    private static void Require(bool condition, string detail)
    {
        if (!condition) throw new InvalidOperationException(detail);
    }

    private static void TestGeometry()
    {
        Point topLeft = new Point(-40, -30);
        Point bottomRight = new Point(20, 10);
        Point topRight = new Point(20, -30);
        Point bottomLeft = new Point(-40, 10);
        Rectangle expected = new Rectangle(-40, -30, 60, 40);
        Require(Geometry.Between(topLeft, bottomRight) == expected &&
            Geometry.Between(bottomRight, topLeft) == expected &&
            Geometry.Between(topRight, bottomLeft) == expected &&
            Geometry.Between(bottomLeft, topRight) == expected, "Drag bounds differ");
    }

    private static SnipCanvas MakeCanvas()
    {
        var canvas = new SnipCanvas { Size = new Size(132, 92) };
        // The 200 × 120 image appears at half scale, with a 16-pixel inset.
        canvas.SetImage(MakeImage());
        return canvas;
    }

    private static Bitmap MakeImage()
    {
        var image = new Bitmap(200, 120);
        using (Graphics graphics = Graphics.FromImage(image)) graphics.Clear(Color.White);
        return image;
    }

    private static void Mark(SnipCanvas canvas, MarkKind kind, Point start, Point end)
    {
        canvas.Tool = kind;
        Mouse(canvas, "OnMouseDown", start);
        Mouse(canvas, "OnMouseUp", end);
    }

    private static void Mouse(SnipCanvas canvas, string method, Point point)
    {
        var args = new MouseEventArgs(MouseButtons.Left, 1, point.X, point.Y, 0);
        typeof(SnipCanvas).GetMethod(method, Instance).Invoke(canvas, new object[] { args });
    }

    private static void TestAnnotations()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            Mark(canvas, MarkKind.Arrow, new Point(24, 28), new Point(48, 28));
            Mark(canvas, MarkKind.Box, new Point(58, 35), new Point(72, 48));
            Mark(canvas, MarkKind.Step, new Point(90, 46), new Point(90, 46));
            Mark(canvas, MarkKind.Step, new Point(98, 65), new Point(98, 65));
            using (Bitmap output = canvas.Export())
            {
                Require(output.GetPixel(35, 24).ToArgb() == Color.OrangeRed.ToArgb(), "Arrow stroke absent");
                Require(output.GetPixel(96, 38).ToArgb() == Color.OrangeRed.ToArgb(), "Box edge absent");
                Require(output.GetPixel(138, 60).ToArgb() == Color.OrangeRed.ToArgb(), "First badge absent");
                Require(output.GetPixel(154, 98).ToArgb() == Color.OrangeRed.ToArgb(), "Second badge absent");
            }
        }
    }

    private static void TestRedaction()
    {
        using (SnipCanvas canvas = MakeCanvas())
        using (var png = new MemoryStream())
        {
            Mark(canvas, MarkKind.Redact, new Point(46, 41), new Point(26, 26));
            using (Bitmap output = canvas.Export()) output.Save(png, ImageFormat.Png);
            png.Position = 0;
            using (var decoded = new Bitmap(png))
            {
                Require(decoded.Size == new Size(200, 120), "Export lost original dimensions");
                for (int y = 19; y <= 50; y++)
                    for (int x = 19; x <= 60; x++)
                    {
                        Color expected = x >= 20 && x < 60 && y >= 20 && y < 50 ? Color.Black : Color.White;
                        Require(decoded.GetPixel(x, y).ToArgb() == expected.ToArgb(),
                            String.Format("Incorrect redaction coverage at {0}, {1}", x, y));
                    }
            }
        }
    }

    private static void TestReset()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            Mark(canvas, MarkKind.Redact, new Point(26, 26), new Point(46, 41));
            Mark(canvas, MarkKind.Redact, new Point(56, 26), new Point(76, 41));
            canvas.Undo();
            using (Bitmap output = canvas.Export())
            {
                Require(output.GetPixel(30, 30).ToArgb() == Color.Black.ToArgb(), "Undo removed earlier mark");
                Require(output.GetPixel(90, 30).ToArgb() == Color.White.ToArgb(), "Undo retained latest mark");
            }
            canvas.SetImage(MakeImage());
            using (Bitmap output = canvas.Export())
                Require(output.GetPixel(30, 30).ToArgb() == Color.White.ToArgb(), "New image retained earlier marks");
        }
    }

    private static void TestDiskRecovery()
    {
        string path = Path.Combine(Path.GetTempPath(), "snip-lab-" + Guid.NewGuid() + ".png");
        try
        {
            using (SnipCanvas canvas = MakeCanvas())
            {
                Mark(canvas, MarkKind.Redact, new Point(26, 26), new Point(46, 41));
                bool rejected = false;
                using (var locked = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
                {
                    try
                    {
                        using (Bitmap image = canvas.Export()) image.Save(path, ImageFormat.Png);
                    }
                    catch (System.Runtime.InteropServices.ExternalException) { rejected = true; }
                    catch (IOException) { rejected = true; }
                }
                Require(rejected, "Locked save unexpectedly succeeded");
                using (Bitmap image = canvas.Export()) image.Save(path, ImageFormat.Png);
                using (var decoded = new Bitmap(path))
                {
                    Require(decoded.Size == new Size(200, 120), "Saved file lost resolution");
                    Require(decoded.GetPixel(30, 30).ToArgb() == Color.Black.ToArgb(), "Saved file lost redaction");
                }
            }
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    private static void TestRepeatedExports()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            for (int i = 0; i < 20; i++)
            {
                Bitmap image = MakeImage();
                Color color = Color.FromArgb(i * 10, 40, 80);
                using (Graphics graphics = Graphics.FromImage(image)) graphics.Clear(color);
                canvas.SetImage(image);
                using (Bitmap exported = canvas.Export())
                    Require(exported.GetPixel(0, 0).ToArgb() == color.ToArgb(), "Export contains a stale image");
            }
        }
    }

    private static void TestClipboard()
    {
        using (var editor = new Editor())
        {
            var canvas = (SnipCanvas)typeof(Editor).GetField("canvas", Instance).GetValue(editor);
            canvas.Dock = DockStyle.None;
            canvas.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            canvas.Size = new Size(132, 92);
            canvas.SetImage(MakeImage());
            Mark(canvas, MarkKind.Redact, new Point(26, 26), new Point(46, 41));

            using (Bitmap expectedImage = canvas.Export())
                Require(expectedImage.GetPixel(20, 20).ToArgb() == Color.Black.ToArgb(),
                    "The test redaction was not applied at the expected position");
            typeof(Editor).GetMethod("Copy", Instance).Invoke(editor, null);
            using (Image pasted = Clipboard.GetImage())
            {
                Require(pasted != null, "Clipboard does not contain an image");
                Require(pasted.Size == new Size(200, 120), "Clipboard image lost resolution");
                using (var bitmap = new Bitmap(pasted))
                {
                    for (int y = 0; y < bitmap.Height; y++)
                        for (int x = 0; x < bitmap.Width; x++)
                        {
                            Color expected = x >= 20 && x < 60 && y >= 20 && y < 50
                                ? Color.Black : Color.White;
                            Require(bitmap.GetPixel(x, y).ToArgb() == expected.ToArgb(),
                                String.Format("Unexpected clipboard pixel at {0}, {1}", x, y));
                        }
                }
            }
        }
    }

    private static object CanvasCall(SnipCanvas canvas, string name, params object[] args)
    {
        return typeof(SnipCanvas).GetMethod(name, Instance).Invoke(canvas, args);
    }

    private static Rectangle Bounds(SnipCanvas canvas)
    {
        return (Rectangle)CanvasCall(canvas, "ImageBounds");
    }

    private static void Wheel(SnipCanvas canvas, Point point, int delta)
    {
        CanvasCall(canvas, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, point.X, point.Y, delta));
    }

    private static void Drag(SnipCanvas canvas, MouseButtons button, Point start, Point end)
    {
        CanvasCall(canvas, "OnMouseDown", new MouseEventArgs(button, 1, start.X, start.Y, 0));
        CanvasCall(canvas, "OnMouseMove", new MouseEventArgs(button, 0, end.X, end.Y, 0));
        CanvasCall(canvas, "OnMouseUp", new MouseEventArgs(button, 1, end.X, end.Y, 0));
    }

    private static MarkKind Tool(string name)
    {
        return (MarkKind)Enum.Parse(typeof(MarkKind), name);
    }

    private static void TestZoom()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            Point pointer = new Point(41, 31);
            Wheel(canvas, pointer, 120);
            Require(Bounds(canvas) == new Rectangle(11, 13, 120, 72), "Zoom moved the image point under the pointer");
            Wheel(canvas, pointer, -120);
            Require(Bounds(canvas) == new Rectangle(16, 16, 100, 60), "Wheel down did not restore the initial view");
            Wheel(canvas, pointer, 12000);
            Require(Bounds(canvas).Size == new Size(800, 480), "Maximum zoom was not enforced");
            Wheel(canvas, pointer, -12000);
            Require(Bounds(canvas).Size == new Size(25, 15), "Minimum zoom was not enforced");
        }
    }

    private static void TestWheelOutsideSnip()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            Rectangle before = Bounds(canvas);
            Point margin = new Point(4, 4);
            Require(canvas.ClientRectangle.Contains(margin) && !before.Contains(margin), "Invalid margin fixture");
            Wheel(canvas, margin, 120);
            Require(Bounds(canvas) == before, "Scrolling the margin zoomed or moved the snip");
        }
    }

    private static void TestPanAndFit()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            Rectangle fit = Bounds(canvas);
            Wheel(canvas, new Point(66, 46), 120);
            Rectangle zoomed = Bounds(canvas);
            canvas.Tool = Tool("Hand");
            Drag(canvas, MouseButtons.Left, new Point(50, 40), new Point(60, 46));
            Require(Bounds(canvas).Location == new Point(zoomed.X + 10, zoomed.Y + 6), "Hand drag did not pan");
            canvas.Tool = MarkKind.Arrow;
            Drag(canvas, MouseButtons.Middle, new Point(60, 46), new Point(55, 42));
            Require(Bounds(canvas).Location == new Point(zoomed.X + 5, zoomed.Y + 2), "Middle drag did not pan");
            Drag(canvas, MouseButtons.Middle, new Point(55, 42), new Point(2000, 2000));
            Require(Bounds(canvas).Left <= canvas.Width - 24 && Bounds(canvas).Top <= canvas.Height - 24,
                "Pan moved the entire image outside the viewport");
            using (Bitmap image = canvas.Export())
                Require(image.GetPixel(80, 40).ToArgb() == Color.White.ToArgb(), "Pan added an annotation");
            CanvasCall(canvas, "ResetView");
            Require(Bounds(canvas) == fit, "Fit did not reset zoom and pan");
            Wheel(canvas, new Point(66, 46), 240);
            canvas.SetImage(MakeImage());
            Require(Bounds(canvas) == fit, "New capture inherited the previous view");
        }
    }

    private static void TestLine()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            Wheel(canvas, new Point(66, 46), 120);
            Drag(canvas, MouseButtons.Middle, new Point(60, 45), new Point(66, 51));
            Rectangle view = Bounds(canvas);
            Mark(canvas, Tool("Line"), new Point(view.X + 12, view.Y + 24), new Point(view.X + 72, view.Y + 24));
            using (Bitmap image = canvas.Export())
            {
                Require(image.GetPixel(70, 40).ToArgb() == Color.OrangeRed.ToArgb(), "Horizontal line missed the expected row");
                Require(image.GetPixel(70, 50).ToArgb() == Color.White.ToArgb(), "Line marked pixels off its path");
            }
            canvas.Undo();
            Mark(canvas, Tool("Line"), new Point(view.X + 24, view.Y + 12), new Point(view.X + 24, view.Y + 48));
            using (Bitmap image = canvas.Export())
                Require(image.GetPixel(40, 40).ToArgb() == Color.OrangeRed.ToArgb(), "Vertical line did not render");
            canvas.Undo();
            using (Bitmap image = canvas.Export())
                Require(image.GetPixel(40, 40).ToArgb() == Color.White.ToArgb(), "Undo left a line behind");
        }
    }

    private static void TestExportFormats()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            Mark(canvas, MarkKind.Redact, new Point(26, 26), new Point(46, 41));
            Wheel(canvas, new Point(66, 46), 1200);
            Drag(canvas, MouseButtons.Middle, new Point(66, 46), new Point(100, 60));
            foreach (ImageFormat format in new[] { ImageFormat.Png, ImageFormat.Jpeg })
            {
                using (var stream = new MemoryStream())
                {
                    using (Bitmap image = canvas.Export()) image.Save(stream, format);
                    stream.Position = 0;
                    using (var decoded = new Bitmap(stream))
                    {
                        Require(decoded.RawFormat.Guid == format.Guid && decoded.Size == new Size(200, 120),
                            "Export changed the format or cropped the capture");
                        Color redacted = decoded.GetPixel(40, 35);
                        Color corner = decoded.GetPixel(199, 119);
                        Require(redacted.R < 8 && redacted.G < 8 && redacted.B < 8 &&
                            corner.R > 247 && corner.G > 247 && corner.B > 247, "Export changed the redaction or image corner");
                    }
                }
            }
        }
    }

    private static void TestSlackValidation()
    {
        using (var dialog = new SlackDialog("invalid-token", "invalid-channel", MakeImage(), "test.png"))
        {
            typeof(SlackDialog).GetMethod("Post", Instance).Invoke(dialog, null);
            var status = (Label)typeof(SlackDialog).GetField("status", Instance).GetValue(dialog);
            Require(status.Text.Contains("xoxb-") && status.Text.Contains("channel ID"), "Invalid credentials were not explained");
        }
    }

    private static void TestEmptyMarks()
    {
        using (SnipCanvas canvas = MakeCanvas())
        {
            canvas.Undo();
            foreach (MarkKind kind in new[] { MarkKind.Arrow, MarkKind.Box, MarkKind.Redact })
                Mark(canvas, kind, new Point(26, 26), new Point(26, 26));
            using (Bitmap output = canvas.Export())
                Require(output.GetPixel(20, 20).ToArgb() == Color.White.ToArgb(), "Zero-size gesture created a mark");
            canvas.Undo();
        }
    }
}
