using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;

public interface IMethodInheritanceValidationStrategy
{
    MethodInheritanceType AppliesTo { get; }

    void Validate(CreateMethodImplementationEntityArgs args, ClassEntity classEntity);
}
