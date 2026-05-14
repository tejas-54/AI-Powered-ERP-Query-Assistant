namespace ERPQueryTool.Shared.Models;

public class NLQueryRequest
{
    public string Question { get; set; } = string.Empty;
}

public class NLQueryResponse
{
    public bool Success { get; set; }
    public string GeneratedSQL { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public List<Dictionary<string, object?>> Rows { get; set; } = new();
    public List<string> Columns { get; set; } = new();
    public long ExecutionTimeMs { get; set; }
}