using System.Text;
using System.Text.Json;

namespace MyWorkout.Api.Services;

// Chyba při komunikaci s AI službou. Controller ji převede na odpověď 503.
public class AiServiceException : Exception
{
    public AiServiceException(string message) : base(message)
    {
    }
}

// Jedna zpráva která se posílá AI službě ("user" nebo "assistant").
public record AiMessage(string Role, string Content);

// Posílá dotazy do Claude API přes obyčejné HTTP.
// Nastavení (klíč, model, adresa) bere z konfigurace, klíč je v User Secrets.
public class AiTrainerClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<AiTrainerClient> _logger;

    public AiTrainerClient(HttpClient http, IConfiguration config, ILogger<AiTrainerClient> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    // Je vyplněný API klíč? Bez něj AI trenér nefunguje, ale zbytek aplikace ano.
    public bool IsConfigured => !string.IsNullOrWhiteSpace(_config["Anthropic:ApiKey"]);

    public async Task<string> AskAsync(string systemPrompt, IReadOnlyList<AiMessage> messages, CancellationToken cancellationToken)
    {
        if (!IsConfigured)
            throw new AiServiceException("AI trenér není nastavený (chybí Anthropic:ApiKey).");

        var baseUrl = _config["Anthropic:BaseUrl"] ?? "https://api.anthropic.com";

        // Tělo požadavku podle dokumentace Messages API.
        var body = new
        {
            model = _config["Anthropic:Model"] ?? "claude-haiku-5-5",
            max_tokens = _config.GetValue("Anthropic:MaxTokens", 2048),
            system = systemPrompt,
            messages = messages.Select(m => new { role = m.Role, content = m.Content }),
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/v1/messages");
        request.Headers.Add("x-api-key", _config["Anthropic:ApiKey"]);
        request.Headers.Add("anthropic-version", "2023-06-01");
        // Tělo převedeno na JSON text (s pevnou délkou, ne po částech).
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "AI služba neodpověděla.");
            throw new AiServiceException("AI služba neodpověděla.");
        }

        using (response)
        {
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                // Do logu jen kód a začátek odpovědi, nikdy ne API klíč.
                _logger.LogWarning("AI služba vrátila {Status}: {Body}", (int)response.StatusCode,
                    json.Length > 300 ? json[..300] : json);
                throw new AiServiceException($"AI služba vrátila chybu {(int)response.StatusCode}.");
            }

            return ReadText(json);
        }
    }

    // Z odpovědi vezme text. odpověď může obsahovat i jiné bloky (např. "thinking") a ty přeskočí.
    private static string ReadText(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var text = new StringBuilder();

        if (doc.RootElement.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array)
        {
            foreach (var block in content.EnumerateArray())
            {
                if (block.TryGetProperty("type", out var type) && type.GetString() == "text"
                    && block.TryGetProperty("text", out var value))
                {
                    text.Append(value.GetString());
                }
            }
        }

        var result = text.ToString().Trim();
        if (result.Length == 0)
            throw new AiServiceException("AI služba nevrátila žádný text.");
        return result;
    }
}