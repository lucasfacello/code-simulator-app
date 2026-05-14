using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.LocalVariable.Entities;

public sealed record LocalVariableEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = null!;
    public Guid DataTypeId { get; init; }
    public DataTypeEntity DataType { get; init; } = null!;
    public Guid MethodImplementationId { get; init; }
    public MethodImplementationEntity MethodImplementationAssociated { get; init; } = null!;
    public Guid InstantiatedTypeId { get; set; }
    public DataTypeEntity InstantiatedType { get; set; } = null!;
}
