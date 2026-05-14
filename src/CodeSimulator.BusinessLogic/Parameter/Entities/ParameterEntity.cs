using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.BusinessLogic.Parameter.Entities;

public sealed record ParameterEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = null!;
    public Guid DataTypeId { get; init; }
    public DataTypeEntity DataType { get; init; } = null!;
    public Guid MethodSignatureAssociatedId { get; init; }
    public MethodSignatureEntity MethodSignatureAssociated { get; init; } = null!;
    public Guid InstantiatedTypeId { get; init; }
    public DataTypeEntity InstantiatedType { get; set; } = null!;
}
