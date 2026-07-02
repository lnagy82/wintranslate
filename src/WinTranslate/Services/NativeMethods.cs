using System.Runtime.InteropServices;

namespace WinTranslate.Services;

internal static class NativeMethods
{
    private const int InputKeyboard = 1;
    private const uint KeyEventFKeyUp = 0x0002;
    private const ushort VkShift = 0x10;
    private const ushort VkControl = 0x11;
    private const ushort VkMenu = 0x12;
    private const ushort VkC = 0x43;
    private const ushort VkV = 0x56;

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public int type;
        public InputUnion u;
    }

    // Must be 32 bytes to match the real Win32 INPUT union on x64 (its largest member is
    // MOUSEINPUT, which we don't otherwise use). Without this, Marshal.SizeOf<Input>()
    // comes out too small, SendInput rejects the whole call with ERROR_INVALID_PARAMETER,
    // and 0 events are ever delivered.
    [StructLayout(LayoutKind.Explicit, Size = 32)]
    private struct InputUnion
    {
        [FieldOffset(0)] public KeyboardInput ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardInput
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, Input[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    public static extern int GetClipboardSequenceNumber();

    [DllImport("user32.dll")]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [StructLayout(LayoutKind.Sequential)]
    public struct Point
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll")]
    public static extern bool GetCursorPos(out Point lpPoint);

    private const uint MonitorDefaultToNearest = 2;

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromPoint(Point pt, uint dwFlags);

    [DllImport("shcore.dll")]
    private static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);

    /// <summary>
    /// Scale factor (1.0 = 96 DPI) of the monitor under the given physical-pixel point.
    /// Needed because GetCursorPos/Screen.WorkingArea return physical pixels while WPF's
    /// Window.Left/Top are device-independent units - mixing them without conversion
    /// pushes the popup further off-screen the more the display is scaled.
    /// </summary>
    public static double GetDpiScaleForPoint(Point pt)
    {
        var monitor = MonitorFromPoint(pt, MonitorDefaultToNearest);
        if (monitor != IntPtr.Zero && GetDpiForMonitor(monitor, 0, out var dpiX, out _) == 0)
            return dpiX / 96.0;
        return 1.0;
    }

    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    public static void SendCtrlC() => SendCtrlKey(VkC);

    public static void SendCtrlV() => SendCtrlKey(VkV);

    private static void SendCtrlKey(ushort vk)
    {
        var inputs = new[]
        {
            // Force Shift/Alt up first: our hotkey is Ctrl+Shift+T, so Shift is often
            // still physically held when this runs, which would turn "Ctrl+C" into
            // "Ctrl+Shift+C" (ignored by most apps) unless we clear it explicitly.
            KeyInput(VkShift, true),
            KeyInput(VkMenu, true),
            KeyInput(VkControl, false),
            KeyInput(vk, false),
            KeyInput(vk, true),
            KeyInput(VkControl, true),
        };
        var accepted = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<Input>());
        var error = accepted != inputs.Length ? Marshal.GetLastWin32Error() : 0;
        AppLog.Write($"SendCtrlKey(vk=0x{vk:X2}): SendInput accepted {accepted}/{inputs.Length} events" +
                     (error != 0 ? $", GetLastError={error}" : string.Empty));
    }

    private static Input KeyInput(ushort vk, bool keyUp) => new()
    {
        type = InputKeyboard,
        u = new InputUnion
        {
            ki = new KeyboardInput
            {
                wVk = vk,
                wScan = 0,
                dwFlags = keyUp ? KeyEventFKeyUp : 0,
                time = 0,
                dwExtraInfo = IntPtr.Zero,
            },
        },
    };
}
