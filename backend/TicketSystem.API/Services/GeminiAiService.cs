using System.Text;
using System.Text.Json;
using TicketSystem.API.Interfaces;

namespace TicketSystem.API.Services;

public class GeminiAiService(IConfiguration config, ILogger<GeminiAiService> logger) : IAiService
{
    private static readonly HttpClient _http = new();

    public async Task<string?> GenerateSummaryAsync(string description)
    {
        var apiKey = config["Gemini:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogWarning("Gemini API key not configured — skipping AI summary.");
            return null;
        }

        try
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var body = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = $"Summarize the following customer support issue in one short sentence (max 15 words):\n\n{description}" }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Gemini API returned {Status}", response.StatusCode);
                return null;
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);

            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text?.Trim();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to generate AI summary");
            return null;
        }
    }
}
