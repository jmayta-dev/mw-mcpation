using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MunayWorkers.Mcp.Server.Common;
using MunayWorkers.Mcp.Server.Entities;

namespace MunayWorkers.Mcp.Server.Infrastructure.Database;

public class MssqlRepository(IDbConnection connection) : IMssqlRepository
{
    private bool _disposed = false;
    private readonly SqlConnection _connection = (SqlConnection)connection;

    #region Disposable Support
    public void Dispose()
    {
        if (_disposed) return;

        _disposed = true;

        GC.SuppressFinalize(this);
    }
    #endregion

    public async Task<TableStructure> GetTableStructureAsync(
        string tableFullName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(tableFullName))
            return new TableStructure();

        CommandDefinition command = new(
            commandText: "mw.usp_GetTableSchema",
            commandType: CommandType.StoredProcedure,
            parameters: new { fullNameObject = tableFullName },
            cancellationToken: cancellationToken);

        IReadOnlyList<TableStructureRow> rows = (
            await _connection.QueryAsync<TableStructureRow>(command))
            .ToList();

        TableStructureRow? tableRow = rows
            .FirstOrDefault(row =>
                row.ObjectId > 0 &&
                string.Equals(row.Type, "USER_TABLE", StringComparison.OrdinalIgnoreCase));

        if (tableRow is null)
            return new TableStructure();

        List<ColumnTable> columns = rows
            .Where(row =>
                row.ObjectId > 0 &&
                !string.Equals(row.Type, "USER_TABLE", StringComparison.OrdinalIgnoreCase))
            .Select(row => new ColumnTable
            {
                Id = row.ObjectId,
                Name = row.Name,
                SqlDbType = row.Type,
                Description = row.Description,
                MaxLength = row.MaxLength ?? 0,
                Precision = row.Precision ?? 0,
                Scale = row.Scale ?? 0,
                IsNullable = row.IsNullable,
                IsIdentity = row.IsIdentity
            })
            .ToList();

        return new TableStructure
        {
            Id = tableRow.ObjectId,
            Name = tableRow.Name,
            Description = tableRow.Description,
            Columns = columns,
        };
    }
}

