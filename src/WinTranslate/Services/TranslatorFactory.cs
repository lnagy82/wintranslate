using WinTranslate.Models;

namespace WinTranslate.Services;

public static class TranslatorFactory
{
    public static ITranslator Create(AppSettings settings) => settings.Backend switch
    {
        TranslationBackend.DeepL when !string.IsNullOrWhiteSpace(settings.DeepLApiKey) => new DeepLTranslateClient(settings.DeepLApiKey),
        _ => new GoogleTranslateClient(),
    };
}
