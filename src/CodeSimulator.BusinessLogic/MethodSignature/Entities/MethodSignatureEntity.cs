using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.MethodSignature.Entities;

public class MethodSignatureEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public Guid ReturnTypeId { get; init; }
    public DataTypeEntity ReturnType { get; init; } = null!;
    public Guid? InterfaceAssociatedId { get; init; }
    public InterfaceEntity? InterfaceAssociated { get; init; }
    public MethodImplementationEntity? MethodImplementation { get; set; }
    public Guid? MethodImplementationId { get; set; }
    public List<ParameterEntity> Parameters { get; set; } = [];
}
