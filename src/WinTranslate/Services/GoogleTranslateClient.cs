using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace WinTranslate.Services;

/// <summary>
/// Uses the undocumented translate.googleapis.com endpoint (no API key).
/// Not officially supported by Google and may change or rate-limit without notice.
/// </summary>
public sealed class GoogleTranslateClient : ITranslator
{
    private static readonly HttpClient Http = new();

    public string Name => "Google";

    public async Task<TranslationResult> TranslateAsync(string text, string targetLanguage, CancellationToken cancellationToken = default)
    {
        var url = "https://translate.googleapis.com/translate_a/single" +
                   "?client=gtx&sl=auto&tl=" + Uri.EscapeDataString(targetLanguage) +
                   "&dt=t&q=" + Uri.EscapeDataString(text);

        using var response = await Http.GetAsync(url, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(body);

        var root = doc.RootElement.EnumerateArray().ToArray();
        var sentences = root[0].EnumerateArray();

        var sb = new StringBuilder();
        foreach (var sentence in sentences)
        {
            var parts = sentence.EnumerateArray().ToArray();
            if (parts.Length > 0 && parts[0].ValueKind == JsonValueKind.String)
                sb.Append(parts[0].GetString());
        }

        var detected = root.Length > 2 && root[2].ValueKind == JsonValueKind.String
            ? root[2].GetString() ?? "auto"
            : "auto";

        return new TranslationResult(text, sb.ToString(), detected, targetLanguage);
    }
}
