using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;

public sealed class RegularMethodValidationStrategy(IClassEntityRepository classEntityRepository)
    : IMethodInheritanceValidationStrategy
{
    public MethodInheritanceType AppliesTo => MethodInheritanceType.Regular;

    public void Validate(CreateMethodImplementationEntityArgs args, ClassEntity classEntity)
    {
        var current = classEntityRepository.GetClassByNameWithMethods(classEntity.BaseClass.Name);
        while(current != null)
        {
            var sealedConflict = current.MethodImplementations.FirstOrDefault(m =>
                m.MethodSignature.Name.Equals(args.Name, StringComparison.OrdinalIgnoreCase) &&
                m.MethodSignature.Parameters.Count == 0 &&
                m.InheritanceType == MethodInheritanceType.Sealed);

            if(sealedConflict != null)
            {
                throw new BusinessLogicException(
                    $"Cannot define regular method '{args.Name}' in class '{classEntity.Name}' because it would override sealed method '{sealedConflict.MethodSignature.Name}' in base class '{current.Name}'.");
            }

            var conflict = current.MethodImplementations.Any(m =>
                m.MethodSignature.Name.Equals(args.Name, StringComparison.OrdinalIgnoreCase) &&
                m.MethodSignature.Parameters.Count == 0 &&
                m.InheritanceType != MethodInheritanceType.Abstract);

            if(conflict)
            {
                throw new BusinessLogicException(
                    $"Cannot define regular method '{args.Name}' in class '{classEntity.Name}' because a method with the same name (and no parameters) exists in base class '{current.Name}'.");
            }

            current = current.BaseClass;
        }
    }
}
