namespace WinTranslate.Services;

/// <summary>
/// Captures the currently selected text in whatever application is focused by
/// simulating Ctrl+C and reading the clipboard, then restores the clipboard's
/// previous contents so the user's own copy history isn't disturbed.
/// </summary>
public static class ClipboardCapture
{
    public static async Task<string?> CaptureSelectionAsync()
    {
        System.Windows.IDataObject? backup = null;
        try
        {
            backup = System.Windows.Clipboard.GetDataObject();
        }
        catch
        {
            // Clipboard can be locked by another process; proceed without a backup.
        }

        try
        {
            System.Windows.Clipboard.Clear();
        }
        catch
        {
            // Clipboard can be locked by another process; proceed anyway and rely on
            // the sequence-number check below to avoid picking up stale content.
        }

        var sequenceBeforeCopy = NativeMethods.GetClipboardSequenceNumber();
        NativeMethods.SendCtrlC();
        AppLog.Write($"CaptureSelection: Ctrl+C sent, clipboard sequence before = {sequenceBeforeCopy}");

        string? captured = null;
        var attempts = 0;
        for (var i = 0; i < 30; i++)
        {
            attempts = i + 1;
            await Task.Delay(25);
            try
            {
                var sequenceNow = NativeMethods.GetClipboardSequenceNumber();
                if (sequenceNow != sequenceBeforeCopy && System.Windows.Clipboard.ContainsText())
                {
                    captured = System.Windows.Clipboard.GetText();
                    AppLog.Write($"CaptureSelection: sequence changed to {sequenceNow} after {attempts} attempts, captured {captured.Length} chars");
                    break;
                }
            }
            catch (Exception ex)
            {
                AppLog.Write($"CaptureSelection: clipboard read failed on attempt {attempts}: {ex.Message}");
            }
        }

        if (captured is null)
        {
            AppLog.Write($"CaptureSelection: gave up after {attempts} attempts, clipboard sequence never changed " +
                         $"(still {NativeMethods.GetClipboardSequenceNumber()}) - the target app likely never received the Ctrl+C keystroke");
        }

        try
        {
            if (backup is not null)
                System.Windows.Clipboard.SetDataObject(backup, true);
            else
                System.Windows.Clipboard.Clear();
        }
        catch
        {
            // Best-effort restore; nothing we can do if the clipboard is locked.
        }

        return string.IsNullOrWhiteSpace(captured) ? null : captured;
    }

    public static void SetText(string text) => System.Windows.Clipboard.SetText(text);

    public static void PasteIntoForegroundWindow(IntPtr targetWindow)
    {
        NativeMethods.SetForegroundWindow(targetWindow);
        NativeMethods.SendCtrlV();
    }
}
