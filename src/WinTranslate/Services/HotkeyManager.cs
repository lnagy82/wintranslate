using System.Windows.Interop;

namespace WinTranslate.Services;

/// <summary>Registers a system-wide hotkey using a hidden message-only window.</summary>
public sealed class HotkeyManager : IDisposable
{
    private const int WmHotkey = 0x0312;
    private const uint ModControl = 0x0002;
    private const uint ModShift = 0x0004;
    private const uint VkT = 0x54;
    private const int HotkeyId = 9000;

    private readonly HwndSource _source;

    public event Action? HotkeyPressed;

    public HotkeyManager()
    {
        var parameters = new HwndSourceParameters("WinTranslateHotkeyWindow")
        {
            Width = 0,
            Height = 0,
            WindowStyle = 0,
        };
        _source = new HwndSource(parameters);
        _source.AddHook(WndProc);

        if (!NativeMethods.RegisterHotKey(_source.Handle, HotkeyId, ModControl | ModShift, VkT))
        {
            throw new InvalidOperationException(
                "Nem sikerult regisztralni a Ctrl+Shift+T gyorsbillentyut. Lehet, hogy mas program mar hasznalja.");
        }
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey && wParam.ToInt32() == HotkeyId)
        {
            HotkeyPressed?.Invoke();
            handled = true;
        }

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        NativeMethods.UnregisterHotKey(_source.Handle, HotkeyId);
        _source.RemoveHook(WndProc);
        _source.Dispose();
    }
}
