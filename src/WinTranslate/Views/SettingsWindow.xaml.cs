using System.Windows;
using WinTranslate.Localization;
using WinTranslate.Models;
using WinTranslate.Services;

namespace WinTranslate.Views;

public partial class SettingsWindow : Window
{
    public AppSettings Result { get; private set; }

    public SettingsWindow(AppSettings current)
    {
        InitializeComponent();
        Result = current;

        ApplyLabels();

        BackendCombo.SelectedIndex = current.Backend == TranslationBackend.DeepL ? 1 : 0;
        DeepLKeyBox.Text = current.DeepLApiKey;
        UiLanguageCombo.SelectedIndex = current.UiLanguage == "en" ? 1 : 0;
        PasteOnEnterCheck.IsChecked = current.PasteOnEnter;
    }

    private void ApplyLabels()
    {
        TitleText.Text = Strings.Get("Settings.Title");
        Title = Strings.Get("Settings.Title");
        BackendLabel.Text = Strings.Get("Settings.Backend");
        DeepLKeyLabel.Text = Strings.Get("Settings.DeepLKey");
        UiLanguageLabel.Text = Strings.Get("Settings.UiLanguage");
        PasteOnEnterCheck.Content = Strings.Get("Settings.PasteOnEnter");
        HotkeyLabel.Text = Strings.Get("Settings.Hotkey");
        TestButton.Content = Strings.Get("Settings.Test");
        SaveButton.Content = Strings.Get("Settings.Save");
        CancelButton.Content = Strings.Get("Settings.Cancel");
    }

    private async void OnTestClick(object sender, RoutedEventArgs e)
    {
        const string testPhrase = "Hello, this is a test.";

        TestButton.IsEnabled = false;
        TestResultText.Text = Strings.Get("Settings.TestRunning");

        var snapshot = new AppSettings
        {
            Backend = BackendCombo.SelectedIndex == 1 ? TranslationBackend.DeepL : TranslationBackend.Google,
            DeepLApiKey = DeepLKeyBox.Text.Trim(),
        };

        try
        {
            var translator = TranslatorFactory.Create(snapshot);
            var translationService = new TranslationService(translator);
            var result = await translationService.TranslateAsync(testPhrase);
            AppLog.Write($"Settings test translation OK via {translator.Name}: {result.DetectedSourceLanguage} -> {result.TargetLanguage}");
            TestResultText.Text = $"{Strings.Get("Settings.TestOk")} ({translator.Name}): {result.TranslatedText}";
        }
        catch (Exception ex)
        {
            AppLog.Write($"Settings test translation failed: {ex}");
            TestResultText.Text = $"{Strings.Get("Settings.TestFailed")}: {ex.Message}";
        }
        finally
        {
            TestButton.IsEnabled = true;
        }
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        Result = new AppSettings
        {
            Backend = BackendCombo.SelectedIndex == 1 ? TranslationBackend.DeepL : TranslationBackend.Google,
            DeepLApiKey = DeepLKeyBox.Text.Trim(),
            UiLanguage = UiLanguageCombo.SelectedIndex == 1 ? "en" : "hu",
            PasteOnEnter = PasteOnEnterCheck.IsChecked == true,
        };
        DialogResult = true;
        Close();
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
