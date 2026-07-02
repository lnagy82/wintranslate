namespace WinTranslate.Services;

public sealed record TranslationResult(string SourceText, string TranslatedText, string DetectedSourceLanguage, string TargetLanguage);
