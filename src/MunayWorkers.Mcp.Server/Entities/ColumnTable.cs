namespace MunayWorkers.Mcp.Server.Entities;

public sealed class ColumnTable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SqlDbType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MaxLength { get; set; }
    public int Precision { get; set; }
    public int Scale { get; set; }
    public bool? IsNullable { get; set; }
    public bool IsIdentity { get; set; }
}