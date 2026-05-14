using Microsoft.Data.Sqlite;
using System.Diagnostics;

namespace ERPQueryTool.API.Services;

public class QueryExecutorService
{
    private readonly IConfiguration _config;

    public QueryExecutorService(IConfiguration config) => _config = config;

    public async Task<(List<Dictionary<string, object?>> rows, List<string> columns, long ms, string error)> ExecuteAsync(string sql)
    {
        var rows = new List<Dictionary<string, object?>>();
        var columns = new List<string>();
        var sw = Stopwatch.StartNew();

        try
        {
            var connectionString = _config.GetConnectionString("ERPDatabase") ?? "Data Source=Data/erp.db";

            await using var conn = new SqliteConnection(connectionString);
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandTimeout = 15;

            await using var reader = await cmd.ExecuteReaderAsync();

            for (int i = 0; i < reader.FieldCount; i++)
                columns.Add(reader.GetName(i));

            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                rows.Add(row);
            }

            sw.Stop();
            return (rows, columns, sw.ElapsedMilliseconds, "");
        }
        catch (Exception ex)
        {
            sw.Stop();
            return (rows, columns, sw.ElapsedMilliseconds, ex.Message);
        }
    }
}