using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;

public sealed class OverrideMethodValidationStrategy(
    IClassEntityRepository classEntityRepository)
    : IMethodInheritanceValidationStrategy
{
    public MethodInheritanceType AppliesTo => MethodInheritanceType.Override;

    public void Validate(CreateMethodImplementationEntityArgs args, ClassEntity classEntity)
    {
        var current = classEntityRepository.GetClassByNameWithMethods(classEntity.BaseClass.Name);
        while(current != null)
        {
            var matchingMethod = current.MethodImplementations.FirstOrDefault(m =>
                m.MethodSignature.Name.Equals(args.Name, StringComparison.OrdinalIgnoreCase) &&
                m.MethodSignature.Parameters.Count == 0);

            if(matchingMethod != null)
            {
                if(matchingMethod.InheritanceType == MethodInheritanceType.Sealed)
                {
                    throw new BusinessLogicException(
                        $"Cannot override sealed method '{args.Name}' from class '{current.Name}'");
                }

                if(matchingMethod.InheritanceType is MethodInheritanceType.Virtual
                    or MethodInheritanceType.Abstract
                    or MethodInheritanceType.Override)
                {
                    return;
                }

                throw new BusinessLogicException(
                    $"Cannot override method '{args.Name}' in class '{classEntity.Name}' because the base method in '{current.Name}' is not virtual, abstract or override.");
            }

            current = current.BaseClass;
        }

        throw new BusinessLogicException(
            $"Cannot override method '{args.Name}' in class '{classEntity.Name}' because no matching method was found in the class hierarchy.");
    }
}
