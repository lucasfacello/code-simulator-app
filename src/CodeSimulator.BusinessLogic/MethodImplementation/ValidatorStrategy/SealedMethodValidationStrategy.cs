using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;

public sealed class SealedMethodValidationStrategy(IClassEntityRepository classEntityRepository)
    : IMethodInheritanceValidationStrategy
{
    public MethodInheritanceType AppliesTo => MethodInheritanceType.Sealed;

    public void Validate(CreateMethodImplementationEntityArgs args, ClassEntity classEntity)
    {
        var current = classEntityRepository.GetClassByNameWithMethods(classEntity.BaseClass.Name);
        while(current != null)
        {
            var baseMethod = current.MethodImplementations.FirstOrDefault(m =>
                m.MethodSignature.Name.Equals(args.Name, StringComparison.OrdinalIgnoreCase) &&
                m.MethodSignature.Parameters.Count == 0);

            if(baseMethod != null)
            {
                if(baseMethod.InheritanceType == MethodInheritanceType.Sealed)
                {
                    throw new BusinessLogicException(
                        $"Cannot seal method '{args.Name}' in class '{classEntity.Name}' because the base method in '{current.Name}' is already sealed.");
                }

                if(baseMethod.InheritanceType is MethodInheritanceType.Virtual
                    or MethodInheritanceType.Abstract
                    or MethodInheritanceType.Override)
                {
                    return;
                }

                throw new BusinessLogicException(
                    $"Cannot seal method '{args.Name}' in class '{classEntity.Name}' because the base method in '{current.Name}' is not virtual, abstract or override.");
            }

            current = current.BaseClass;
        }

        throw new BusinessLogicException(
            $"Cannot seal method '{args.Name}' in class '{classEntity.Name}' because there is no method in the base classes to override.");
    }
}
