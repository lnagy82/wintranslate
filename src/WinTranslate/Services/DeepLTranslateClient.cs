using System.Net.Http;
using System.Text.Json;

namespace WinTranslate.Services;

/// <summary>
/// Uses the official DeepL API. Requires an API key (free or pro tier).
/// Free-tier keys end with ":fx" and use a different base URL than pro keys.
/// </summary>
public sealed class DeepLTranslateClient : ITranslator
{
    private static readonly HttpClient Http = new();

    private readonly string _apiKey;
    private readonly string _baseUrl;

    public string Name => "DeepL";

    public DeepLTranslateClient(string apiKey)
    {
        _apiKey = apiKey;
        _baseUrl = apiKey.EndsWith(":fx", StringComparison.OrdinalIgnoreCase)
            ? "https://api-free.deepl.com/v2/translate"
            : "https://api.deepl.com/v2/translate";
    }

    public async Task<TranslationResult> TranslateAsync(string text, string targetLanguage, CancellationToken cancellationToken = default)
    {
        var deeplTarget = ToDeepLLanguageCode(targetLanguage);

        using var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl)
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["auth_key"] = _apiKey,
                ["text"] = text,
                ["target_lang"] = deeplTarget,
            }),
        };

        using var response = await Http.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(body);

        var translation = doc.RootElement.GetProperty("translations").EnumerateArray().First();
        var translatedText = translation.GetProperty("text").GetString() ?? string.Empty;
        var detected = translation.TryGetProperty("detected_source_language", out var lang)
            ? lang.GetString()?.ToLowerInvariant() ?? "auto"
            : "auto";

        return new TranslationResult(text, translatedText, detected, targetLanguage);
    }

    private static string ToDeepLLanguageCode(string targetLanguage) => targetLanguage.ToLowerInvariant() switch
    {
        "en" => "EN-US",
        "hu" => "HU",
        _ => targetLanguage.ToUpperInvariant(),
    };
}
