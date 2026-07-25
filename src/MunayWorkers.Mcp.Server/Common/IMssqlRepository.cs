using MunayWorkers.Mcp.Server.Entities;

namespace MunayWorkers.Mcp.Server.Common;

public interface IMssqlRepository : IDisposable
{
    Task<TableStructure> GetTableStructureAsync(
        string tableFullName,
        CancellationToken cancellationToken = default);
}