namespace WinTranslate.Services;

public interface ITranslator
{
    string Name { get; }

    Task<TranslationResult> TranslateAsync(string text, string targetLanguage, CancellationToken cancellationToken = default);
}
