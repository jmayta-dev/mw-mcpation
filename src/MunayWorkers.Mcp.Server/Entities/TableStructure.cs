namespace MunayWorkers.Mcp.Server.Entities;

public sealed class TableStructure
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<ColumnTable> Columns { get; set; } = [];
}