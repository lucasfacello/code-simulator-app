using CodeSimulator.BusinessLogic.Attribute.Validator;
using CodeSimulator.BusinessLogic.Class.Validator;
using CodeSimulator.BusinessLogic.Interface.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodSignature.Validator;

namespace CodeSimulator.BusinessLogic.Validators;

public sealed class EntityValidators(
    IAttributeEntityValidator attributeEntity,
    IMethodImplementationEntityValidator methodImplementationEntity,
    IClassEntityValidator classEntity,
    IMethodSignatureEntityValidator methodSignatureEntity,
    IInterfaceEntityValidator interfaceEntity)
    : IEntityValidators
{
    public IAttributeEntityValidator Attribute { get; } = attributeEntity;
    public IMethodImplementationEntityValidator MethodImplementation { get; } = methodImplementationEntity;
    public IClassEntityValidator Class { get; } = classEntity;
    public IMethodSignatureEntityValidator MethodSignature { get; } = methodSignatureEntity;
    public IInterfaceEntityValidator Interface { get; } = interfaceEntity;
}
