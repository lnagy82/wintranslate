namespace WinTranslate.Models;

public enum TranslationBackend
{
    Google,
    DeepL,
}

public sealed class AppSettings
{
    public TranslationBackend Backend { get; set; } = TranslationBackend.Google;

    public string DeepLApiKey { get; set; } = string.Empty;

    public string UiLanguage { get; set; } = "hu";

    public bool PasteOnEnter { get; set; } = true;
}
