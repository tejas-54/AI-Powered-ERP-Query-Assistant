using ERPQueryTool.Shared.Models;
using System.Net.Http.Json;

namespace ERPQueryTool.Client.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http) => _http = http;

    public async Task<NLQueryResponse> AskAsync(string question)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/query/ask", new NLQueryRequest { Question = question });
            var result = await response.Content.ReadFromJsonAsync<NLQueryResponse>();
            return result ?? new NLQueryResponse { Success = false, ErrorMessage = "Empty response from server." };
        }
        catch (Exception ex)
        {
            return new NLQueryResponse { Success = false, ErrorMessage = "Connection error: " + ex.Message };
        }
    }
}