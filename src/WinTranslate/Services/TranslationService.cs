namespace WinTranslate.Services;

/// <summary>
/// Implements the hu &lt;-&gt; en auto-toggle: detects the source language on the first call
/// (always translating towards English) and re-translates to Hungarian if the text turned out
/// to already be English.
/// </summary>
public sealed class TranslationService
{
    private readonly ITranslator _translator;

    public TranslationService(ITranslator translator)
    {
        _translator = translator;
    }

    public async Task<TranslationResult> TranslateAsync(string text, CancellationToken cancellationToken = default)
    {
        var toEnglish = await _translator.TranslateAsync(text, "en", cancellationToken).ConfigureAwait(false);

        if (!toEnglish.DetectedSourceLanguage.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            return toEnglish;

        return await _translator.TranslateAsync(text, "hu", cancellationToken).ConfigureAwait(false);
    }
}
