using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.BusinessLogic.Interface.Entities;

public sealed class InterfaceEntity
    : DataTypeEntity
{
    public List<MethodSignatureEntity> MethodSignatures { get; init; } = [];
}
