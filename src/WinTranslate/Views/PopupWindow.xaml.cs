using System.Windows;
using System.Windows.Input;
using WinTranslate.Localization;
using WinTranslate.Services;

namespace WinTranslate.Views;

public partial class PopupWindow : Window
{
    private readonly IntPtr _targetWindow;
    private readonly bool _pasteOnEnter;
    private string? _translatedText;

    public PopupWindow(IntPtr targetWindow, bool pasteOnEnter)
    {
        InitializeComponent();
        _targetWindow = targetWindow;
        _pasteOnEnter = pasteOnEnter;
        HintText.Text = Strings.Get("Popup.Hint");

        PositionNearCursor();

        KeyDown += OnKeyDown;
        Deactivated += (_, _) => Close();
    }

    private void PositionNearCursor()
    {
        NativeMethods.GetCursorPos(out var cursor);

        // GetCursorPos/Screen.WorkingArea are in physical pixels; WPF's Left/Top/ActualWidth
        // are device-independent units. Without dividing by the monitor's DPI scale, the popup
        // drifts further off-screen the more the display is scaled (e.g. 125%/150%) and the
        // further the cursor is from the screen's top-left corner.
        var scale = NativeMethods.GetDpiScaleForPoint(cursor);
        var workAreaPhysical = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point(cursor.X, cursor.Y)).WorkingArea;
        var workArea = new Rect(
            workAreaPhysical.Left / scale,
            workAreaPhysical.Top / scale,
            workAreaPhysical.Width / scale,
            workAreaPhysical.Height / scale);

        Left = cursor.X / scale + 16;
        Top = cursor.Y / scale + 16;

        SizeChanged += (_, _) =>
        {
            if (Left + ActualWidth > workArea.Right) Left = workArea.Right - ActualWidth - 8;
            if (Top + ActualHeight > workArea.Bottom) Top = workArea.Bottom - ActualHeight - 8;
            if (Left < workArea.Left) Left = workArea.Left + 8;
            if (Top < workArea.Top) Top = workArea.Top + 8;
        };
    }

    public void ShowLoading()
    {
        StatusText.Visibility = Visibility.Visible;
        StatusText.Text = Strings.Get("Popup.Translating");
        ResultText.Text = string.Empty;
    }

    public void ShowError(string message)
    {
        StatusText.Visibility = Visibility.Visible;
        StatusText.Text = Strings.Get("Popup.Error");
        ResultText.Text = message;
    }

    public void ShowResult(TranslationResult result)
    {
        _translatedText = result.TranslatedText;
        StatusText.Visibility = Visibility.Visible;
        StatusText.Text = $"{result.DetectedSourceLanguage.ToUpperInvariant()} -> {result.TargetLanguage.ToUpperInvariant()}";
        ResultText.Text = result.TranslatedText;
    }

    private void OnKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                Close();
                break;

            case Key.C when Keyboard.Modifiers == ModifierKeys.Control:
                if (!string.IsNullOrEmpty(_translatedText))
                    ClipboardCapture.SetText(_translatedText);
                break;

            case Key.Enter:
                if (!string.IsNullOrEmpty(_translatedText))
                {
                    ClipboardCapture.SetText(_translatedText);
                    Close();
                    if (_pasteOnEnter && _targetWindow != IntPtr.Zero)
                        ClipboardCapture.PasteIntoForegroundWindow(_targetWindow);
                }

                break;
        }
    }
}
