using System.ComponentModel;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using ModelContextProtocol.Server;
using MunayWorkers.Mcp.Server.Common;
using MunayWorkers.Mcp.Server.Entities;

namespace MunayWorkers.Mcp.Server.Features.Tools;

[McpServerToolType]
public static class MssqlTools
{
    [McpServerTool, Description("Get table structure for object passed by parameter.")]
    public static async Task<string> GetTableStructure(
        IMssqlRepository mssqlRepository,
        [Description("Table full name to get structure for.")] string tableFullName)
    {
        try
        {
            TableStructure tableInfo =
                await mssqlRepository.GetTableStructureAsync(tableFullName);

            if (tableInfo == null || tableInfo.Id == 0)
                return "Unable to retrieve table structure.";

            return string.Concat("\n---\n", JsonSerializer.Serialize(tableInfo));
        }
        catch (SqlException ex)
        {
            return $"Database error while getting table structure: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Tool execution error while getting table structure: {ex.Message}";
        }
    }
}