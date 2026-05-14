using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;

public sealed class VirtualMethodValidationStrategy(IClassEntityRepository classEntityRepository)
    : IMethodInheritanceValidationStrategy
{
    public MethodInheritanceType AppliesTo => MethodInheritanceType.Virtual;

    public void Validate(CreateMethodImplementationEntityArgs args, ClassEntity classEntity)
    {
        var current = classEntityRepository.GetClassByNameWithMethods(classEntity.BaseClass.Name);
        while(current != null)
        {
            var conflict = current.MethodImplementations.Any(m =>
                m.MethodSignature.Name.Equals(args.Name, StringComparison.OrdinalIgnoreCase) &&
                m.MethodSignature.Parameters.Count == 0 &&
                (m.InheritanceType == MethodInheritanceType.Sealed ||
                 m.InheritanceType == MethodInheritanceType.Regular));

            if(conflict)
            {
                throw new BusinessLogicException(
                    $"Cannot declare method '{args.Name}' as virtual in class '{classEntity.Name}' because a regular or sealed method with the same name exists in base class '{current.Name}'.");
            }

            current = current.BaseClass;
        }
    }
}
