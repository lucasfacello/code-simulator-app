using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;

namespace CodeSimulator.BusinessLogic.MethodImplementation.ValidatorFactory;

public sealed class MethodInheritanceValidationFactory(IEnumerable<IMethodInheritanceValidationStrategy> strategies)
{
    private readonly Dictionary<MethodInheritanceType, IMethodInheritanceValidationStrategy> _strategies = strategies.ToDictionary(s => s.AppliesTo);

    public void Validate(CreateMethodImplementationEntityArgs args, ClassEntity classEntity)
    {
        if(_strategies.TryGetValue(args.InheritanceType, out var strategy))
        {
            strategy.Validate(args, classEntity);
        }
    }
}
