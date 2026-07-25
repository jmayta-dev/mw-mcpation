using MunayWorkers.Mcp.Server.Common;
using MunayWorkers.Sunqu.Application.Common.Results;

namespace MunayWorkers.Mcp.Server.Features.Tools;

public static class GetTableStructure
{
    public record Request(string TableFullName);

    public record Response();

    public class Handler(IMssqlRepository mssqlRepository)
    {
        private readonly IMssqlRepository _mssqlRepository = mssqlRepository;
        public async Task<Result<Response>> HandleAsync(
            Request request, CancellationToken cancellationToken = default)
        {
            var getTableStructureResult = await _mssqlRepository
                .GetTableStructureAsync(
                    request.TableFullName,
                    cancellationToken);
            
        }
    }
}