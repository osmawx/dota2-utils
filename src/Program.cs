using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        bool firstInstance;
        using (var instance = new Mutex(true, @"Local\Dota2Utils", out firstInstance))
        {
            if (!firstInstance)
            {
                return;
            }

            NativeMethods.SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                using (var overlay = new Overlay())
                {
                    overlay.Start();
                    Application.Run();
                }
            }
            catch (System.ComponentModel.Win32Exception error)
            {
                MessageBox.Show("Не удалось запустить индикатор. " + error.Message,
                    "Dota 2 Utils", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

internal sealed class DotaWindow : IDisposable
{
    private uint checkedProcess;
    private Process dota;

    public IntPtr GetForeground(out bool newSession)
    {
        newSession = false;
        IntPtr window = NativeMethods.GetForegroundWindow();
        uint processId;
        NativeMethods.GetWindowThreadProcessId(window, out processId);

        if (dota != null && dota.HasExited)
        {
            dota.Dispose();
            dota = null;
            checkedProcess = 0;
        }

        if (processId != 0 && processId != checkedProcess)
        {
            checkedProcess = processId;
            try
            {
                using (var process = Process.GetProcessById((int)processId))
                {
                    if (string.Equals(process.ProcessName, "dota2", StringComparison.OrdinalIgnoreCase)
                        && (dota == null || dota.Id != process.Id))
                    {
                        var next = Process.GetProcessById(process.Id);
                        if (dota != null)
                        {
                            dota.Dispose();
                        }

                        dota = next;
                        newSession = true;
                    }
                }
            }
            catch (ArgumentException)
            {
                // The foreground process can exit between sampling its window and opening it.
            }
            catch (InvalidOperationException)
            {
                // The process can also exit while Windows is resolving its name.
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // Windows can deny access to another foreground process.
            }
        }

        return dota != null && dota.Id == processId && !NativeMethods.IsIconic(window)
            ? window : IntPtr.Zero;
    }

    public void Dispose()
    {
        if (dota != null)
        {
            dota.Dispose();
        }
    }
}

internal static class NativeMethods
{
    internal static bool IsAbove(IntPtr window, IntPtr reference)
    {
        const uint previousWindow = 3;
        for (IntPtr above = GetWindow(reference, previousWindow); above != IntPtr.Zero;
            above = GetWindow(above, previousWindow))
        {
            if (above == window)
            {
                return true;
            }
        }

        return false;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindow(IntPtr window, uint command);

    internal static void RaiseWithoutActivation(IntPtr window)
    {
        var topmost = new IntPtr(-1);
        const uint noSize = 0x0001;
        const uint noMove = 0x0002;
        const uint noActivate = 0x0010;
        SetWindowPos(window, topmost, 0, 0, 0, 0, noSize | noMove | noActivate);
    }

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y,
        int width, int height, uint flags);

    [DllImport("user32.dll")]
    internal static extern bool IsIconic(IntPtr window);

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowRect
    {
        public int Left, Top, Right, Bottom;
    }

    internal static Rectangle GetClientBounds(IntPtr window)
    {
        WindowRect rect;
        var origin = Point.Empty;
        if (GetClientRect(window, out rect) && ClientToScreen(window, ref origin)
            && rect.Right > 0 && rect.Bottom > 0)
        {
            return new Rectangle(origin.X, origin.Y, rect.Right, rect.Bottom);
        }

        return Screen.FromHandle(window).Bounds;
    }

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr window, out WindowRect rect);

    [DllImport("user32.dll")]
    private static extern bool ClientToScreen(IntPtr window, ref Point point);

    [DllImport("user32.dll")]
    internal static extern bool SetProcessDPIAware();

    [DllImport("user32.dll")]
    internal static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    internal static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
}
