using System.Text;
using System.Text.Json;

namespace ERPQueryTool.API.Services;

public class NvidiaAIService
{
    private readonly HttpClient _http;
    private readonly SchemaService _schema;
    private readonly IConfiguration _config;
    private readonly ILogger<NvidiaAIService> _logger;

    private static readonly HashSet<string> BlockedKeywords =
        new(StringComparer.OrdinalIgnoreCase) { "DROP", "DELETE", "UPDATE", "INSERT", "ALTER", "TRUNCATE", "CREATE", "EXEC" };

    public NvidiaAIService(HttpClient http, SchemaService schema, IConfiguration config, ILogger<NvidiaAIService> logger)
    {
        _http = http;
        _schema = schema;
        _config = config;
        _logger = logger;
    }

    public async Task<(string sql, string error)> GenerateSQLAsync(string question)
    {
        var apiKey = _config["NVIDIA_API_KEY"] ?? Environment.GetEnvironmentVariable("NVIDIA_API_KEY");
        if (string.IsNullOrEmpty(apiKey))
            return ("", "NVIDIA API key not configured. Set the NVIDIA_API_KEY environment variable.");

        var systemPrompt =
            "You are an expert SQL generator for an ERP system.\n" +
            _schema.GetSchemaDescription() + "\n\n" +
            "Rules:\n" +
            "1. Return ONLY a valid SQLite SQL SELECT query - no explanation, no markdown, no code blocks.\n" +
            "2. Never use DROP, DELETE, UPDATE, INSERT, ALTER, TRUNCATE.\n" +
            "3. Use proper JOIN syntax for related tables.\n" +
            "4. Use DATE() and date arithmetic for time-based queries.\n" +
            "5. Limit results to 100 rows unless the question asks for a count or sum.\n" +
            "6. If the question is ambiguous, make a reasonable assumption.\n" +
            "7. Always alias columns with readable names using AS keyword.";

        var requestBody = new
        {
            model = "nvidia/nemotron-3-super-120b-a12b",
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = question }
            },
            temperature = 0.1,
            max_tokens = 512
        };

        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await _http.PostAsync("https://integrate.api.nvidia.com/v1/chat/completions", content);
        }
        catch (Exception ex)
        {
            _logger.LogError("NVIDIA API connection error: {msg}", ex.Message);
            return ("", "Failed to connect to NVIDIA API: " + ex.Message);
        }

        var raw = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("NVIDIA API error {code}: {raw}", response.StatusCode, raw);
            return ("", "AI API error: " + response.StatusCode + " - " + raw);
        }

        string sql;
        try
        {
            using var doc = JsonDocument.Parse(raw);
            sql = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to parse NVIDIA response: {msg}", ex.Message);
            return ("", "Failed to parse AI response: " + ex.Message);
        }

        sql = sql.Replace("```sql", "").Replace("```", "").Trim();

        foreach (var keyword in BlockedKeywords)
        {
            if (sql.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                return ("", "Generated query contains blocked keyword '" + keyword + "'. Query rejected for safety.");
        }

        return (sql, "");
    }

    public async Task<string> GenerateSummaryAsync(string question, string sql, List<Dictionary<string, object?>> rows)
    {
        var apiKey = _config["NVIDIA_API_KEY"] ?? Environment.GetEnvironmentVariable("NVIDIA_API_KEY");
        if (string.IsNullOrEmpty(apiKey)) return "";

        var dataPreview = rows.Count == 0
            ? "No results found."
            : rows.Count + " row(s) returned. Sample: " + JsonSerializer.Serialize(rows.Take(3));

        var requestBody = new
        {
            model = "nvidia/nemotron-3-super-120b-a12b",
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = "You are an ERP data analyst. Given a business question, a SQL query, and its result data, write a concise 1-2 sentence plain-English summary of what the data shows. Be specific with numbers. No fluff."
                },
                new
                {
                    role = "user",
                    content = "Question: " + question + "\nSQL: " + sql + "\nData: " + dataPreview
                }
            },
            temperature = 0.3,
            max_tokens = 150
        };

        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _http.PostAsync("https://integrate.api.nvidia.com/v1/chat/completions", content);
            if (!response.IsSuccessStatusCode) return "";
            var raw = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(raw);
            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";
        }
        catch
        {
            return "";
        }
    }
}