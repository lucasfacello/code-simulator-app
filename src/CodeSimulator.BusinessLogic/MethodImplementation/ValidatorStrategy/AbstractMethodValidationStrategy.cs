using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;

public sealed class AbstractMethodValidationStrategy
    : IMethodInheritanceValidationStrategy
{
    public MethodInheritanceType AppliesTo => MethodInheritanceType.Abstract;

    public void Validate(CreateMethodImplementationEntityArgs args, ClassEntity classEntity)
    {
        if(args.Scope == MemberScope.Static)
        {
            throw new BusinessLogicException(
                $"Abstract method '{args.Name}' in class '{classEntity.Name}' cannot be static.");
        }
    }
}
