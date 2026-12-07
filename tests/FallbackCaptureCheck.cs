using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class FallbackCaptureCheck
{
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
    [DllImport("user32.dll")]
    private static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr handle, int id, uint modifiers, uint key);
    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr handle, int id);

    [STAThread]
    private static int Main()
    {
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        int result = 1;
        using (var fixture = new Form { Text = "Snip Lab QA fallback fixture",
            ClientSize = new Size(280, 140), StartPosition = FormStartPosition.Manual,
            Location = new Point(90, 120), BackColor = Color.Gold, TopMost = true })
        using (var editor = new Editor())
        using (var poll = new Timer { Interval = 50 })
        {
            fixture.Paint += (sender, args) => args.Graphics.FillRectangle(Brushes.DodgerBlue, 140, 0, 140, 140);
            fixture.Show();
            bool reserved = RegisterHotKey(fixture.Handle, 8, 0x4006, (uint)Keys.F9);
            int stage = 0;
            DateTime deadline = DateTime.UtcNow.AddSeconds(8);
            var canvas = (SnipCanvas)typeof(Editor).GetField("canvas", PrivateInstance).GetValue(editor);
            poll.Tick += delegate
            {
                Selection selection = null;
                try
                {
                    foreach (Form form in Application.OpenForms)
                        if (form is Selection && form.Visible) selection = (Selection)form;
                    if (DateTime.UtcNow > deadline) throw new Exception("Timed out at stage " + stage);
                    if (stage == 0)
                    {
                        if (canvas.HotkeyAvailable) throw new Exception("Hotkey was available");
                        var layout = (TableLayoutPanel)editor.Controls[0];
                        var toolbar = (ToolStrip)layout.GetControlFromPosition(0, 0);
                        if (toolbar.Items[0].Text != "New snip") throw new Exception("Unexpected capture control");
                        stage = 1;
                        toolbar.Items[0].PerformClick();
                    }
                    else if (stage == 1 && selection != null)
                    {
                        stage = 2;
                        SelectRegion(fixture, selection, new Rectangle(20, 20, 60, 40));
                    }
                    else if (stage == 2 && editor.Visible)
                    {
                        Verify(canvas, new Size(60, 40), Color.Gold);
                        Console.WriteLine("PASS New snip: 60 x 40 gold target");
                        stage = 3;
                        Message message = new Message();
                        object handled = typeof(Editor).GetMethod("ProcessCmdKey", PrivateInstance)
                            .Invoke(editor, new object[] { message, Keys.Control | Keys.N });
                        if (!(bool)handled) throw new Exception("Ctrl+N was not handled");
                    }
                    else if (stage == 3 && selection != null)
                    {
                        stage = 4;
                        SelectRegion(fixture, selection, new Rectangle(160, 30, 80, 50));
                    }
                    else if (stage == 4 && editor.Visible)
                    {
                        Verify(canvas, new Size(80, 50), Color.DodgerBlue);
                        Console.WriteLine("PASS Ctrl+N: 80 x 50 blue target replaced the first image");
                        result = 0;
                        poll.Stop();
                        editor.Close();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("FAIL " + ex.GetBaseException().Message);
                    poll.Stop();
                    if (selection != null) selection.DialogResult = DialogResult.Cancel;
                    editor.BeginInvoke(new Action(editor.Close));
                }
            };
            Console.WriteLine(reserved ? "Fixture reserved Ctrl+Shift+F9" : "Fixture could not reserve Ctrl+Shift+F9");
            poll.Start();
            Application.Run(editor);
            if (reserved && fixture.IsHandleCreated) UnregisterHotKey(fixture.Handle, 8);
        }
        return result;
    }

    private static void SelectRegion(Form fixture, Selection selection, Rectangle area)
    {
        Point start = selection.PointToClient(fixture.PointToScreen(area.Location));
        Point end = selection.PointToClient(fixture.PointToScreen(new Point(area.Right, area.Bottom)));
        Dispatch(selection, "OnMouseDown", start);
        Dispatch(selection, "OnMouseUp", end);
    }

    private static void Dispatch(Selection selection, string method, Point point)
    {
        typeof(Selection).GetMethod(method, PrivateInstance).Invoke(selection,
            new object[] { new MouseEventArgs(MouseButtons.Left, 1, point.X, point.Y, 0) });
    }

    private static void Verify(SnipCanvas canvas, Size size, Color color)
    {
        if (canvas.ImageSize != size)
            throw new Exception("Unexpected capture size " + canvas.ImageSize);
        using (Bitmap image = canvas.Export())
        {
            for (int y = 0; y < image.Height; y++)
                for (int x = 0; x < image.Width; x++)
                    if (image.GetPixel(x, y).ToArgb() != color.ToArgb())
                        throw new Exception("Captured pixels do not match the fixture");
        }
    }
}
