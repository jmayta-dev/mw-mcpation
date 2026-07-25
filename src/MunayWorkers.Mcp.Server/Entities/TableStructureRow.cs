namespace MunayWorkers.Mcp.Server.Entities;

public sealed record TableStructureRow
{
    #region Properties
    public int ObjectId { get; init; }
    public string Name { get; init; } = null!;
    public string Type { get; init; } = null!;
    public string Description { get; init; } = null!;
    public int? MaxLength { get; init; }
    public short? Precision { get; init; }
    public short? Scale { get; init; }
    public bool? IsNullable { get; init; }
    public bool IsIdentity { get; init; }
    #endregion

    #region Constructors
    private TableStructureRow() {}

    public TableStructureRow(
        int objectId,
        string objectName,
        string objectType,
        string objectDescription,
        short precision,
        short scale,
        bool isIdentity,
        int? maxLength = null,
        bool? isNullable = null
        )
    {
        ObjectId = objectId;
        Name = objectName;
        Type = objectType;
        Description = objectDescription;
        MaxLength = maxLength ?? 0;
        Precision = precision;
        Scale = scale;
        IsNullable = isNullable;
        IsIdentity = isIdentity;
    }
    #endregion
}