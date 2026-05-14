using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;

namespace CodeSimulator.BusinessLogic.Attribute.Entities;

public sealed record AttributeEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
    public Guid DataTypeId { get; set; }
    public DataTypeEntity DataType { get; set; } = null!;
    public Guid ClassAssociatedId { get; init; }
    public ClassEntity ClassAssociated { get; init; } = null!;
    public Accessibility Access { get; set; }
    public MemberScope Scope { get; set; }
    public Guid InstantiatedTypeId { get; set; }
    public DataTypeEntity InstantiatedType { get; set; } = null!;
}
