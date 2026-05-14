using ERPQueryTool.API.Services;
using ERPQueryTool.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace ERPQueryTool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueryController : ControllerBase
{
    private readonly NvidiaAIService _ai;
    private readonly QueryExecutorService _executor;
    private readonly ILogger<QueryController> _logger;

    public QueryController(NvidiaAIService ai, QueryExecutorService executor, ILogger<QueryController> logger)
    {
        _ai = ai;
        _executor = executor;
        _logger = logger;
    }

    [HttpPost("ask")]
    public async Task<ActionResult<NLQueryResponse>> Ask([FromBody] NLQueryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest(new NLQueryResponse { Success = false, ErrorMessage = "Question cannot be empty." });

        _logger.LogInformation("NL Query received: {question}", request.Question);

        var (sql, sqlError) = await _ai.GenerateSQLAsync(request.Question);
        if (!string.IsNullOrEmpty(sqlError))
            return Ok(new NLQueryResponse { Success = false, ErrorMessage = sqlError });

        var (rows, columns, ms, execError) = await _executor.ExecuteAsync(sql);
        if (!string.IsNullOrEmpty(execError))
            return Ok(new NLQueryResponse
            {
                Success = false,
                GeneratedSQL = sql,
                ErrorMessage = "SQL execution error: " + execError
            });

        var summary = await _ai.GenerateSummaryAsync(request.Question, sql, rows);

        _logger.LogInformation("Query success: {rows} rows in {ms}ms", rows.Count, ms);

        return Ok(new NLQueryResponse
        {
            Success = true,
            GeneratedSQL = sql,
            Summary = summary,
            Rows = rows,
            Columns = columns,
            ExecutionTimeMs = ms
        });
    }

    [HttpGet("schema")]
    public ActionResult<string> GetSchema([FromServices] SchemaService schema)
    {
        return Ok(schema.GetSchemaDescription());
    }

    [HttpGet("health")]
    public ActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}