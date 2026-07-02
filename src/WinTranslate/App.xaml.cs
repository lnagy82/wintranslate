using System.Windows;
using WinTranslate.Localization;
using WinTranslate.Models;
using WinTranslate.Services;
using WinTranslate.Views;

namespace WinTranslate;

public partial class App : System.Windows.Application
{
    private AppSettings _settings = new();
    private TrayIconManager? _trayIcon;
    private HotkeyManager? _hotkeyManager;
    private PopupWindow? _activePopup;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _settings = SettingsStore.Load();
        Strings.CurrentLanguage = _settings.UiLanguage;

        _trayIcon = new TrayIconManager();
        _trayIcon.SettingsRequested += OnSettingsRequested;
        _trayIcon.ExitRequested += OnExitRequested;

        try
        {
            _hotkeyManager = new HotkeyManager();
            _hotkeyManager.HotkeyPressed += OnHotkeyPressed;
        }
        catch (InvalidOperationException ex)
        {
            System.Windows.MessageBox.Show(ex.Message, "WinTranslate", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async void OnHotkeyPressed()
    {
        AppLog.Write("Hotkey pressed");
        var targetWindow = NativeMethods.GetForegroundWindow();
        AppLog.Write($"Foreground window handle: {targetWindow}");

        _activePopup?.Close();
        var popup = new PopupWindow(targetWindow, _settings.PasteOnEnter);
        _activePopup = popup;

        var selectedText = await ClipboardCapture.CaptureSelectionAsync();
        AppLog.Write($"Captured selection length: {selectedText?.Length ?? 0}");

        if (string.IsNullOrWhiteSpace(selectedText))
        {
            popup.ShowError(Strings.Get("Popup.NoSelection"));
            popup.Show();
            return;
        }

        popup.ShowLoading();
        popup.Show();

        try
        {
            var translator = TranslatorFactory.Create(_settings);
            var translationService = new TranslationService(translator);
            var result = await translationService.TranslateAsync(selectedText);
            AppLog.Write($"Translation OK via {translator.Name}: {result.DetectedSourceLanguage} -> {result.TargetLanguage}");
            ClipboardCapture.SetText(result.TranslatedText);
            popup.ShowResult(result);
        }
        catch (Exception ex)
        {
            AppLog.Write($"Translation failed: {ex}");
            popup.ShowError(ex.Message);
        }
    }

    private void OnSettingsRequested()
    {
        var window = new SettingsWindow(_settings);
        if (window.ShowDialog() == true)
        {
            _settings = window.Result;
            SettingsStore.Save(_settings);
            Strings.CurrentLanguage = _settings.UiLanguage;
            _trayIcon?.RefreshLabels();
        }
    }

    private void OnExitRequested()
    {
        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _hotkeyManager?.Dispose();
        _trayIcon?.Dispose();
        base.OnExit(e);
    }
}
