using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.Namespace.Entities;

namespace CodeSimulator.BusinessLogic.Class.Entities;

public static class PredefinedClassEntities
{
    private static readonly Guid ObjectId = Guid.Parse("030c21ec-8635-48e3-af7e-68fda450daca");
    private static readonly Guid StringId = Guid.Parse("030c21ec-8635-48e3-af7e-68fda450dacb");
    private static readonly Guid DelegateId = Guid.Parse("030c21ec-8635-48e3-af7e-68fda450dacc");
    private static readonly Guid DynamicId = Guid.Parse("030c21ec-8635-48e3-af7e-68fda450dacd");
    private static readonly Guid TypeId = Guid.Parse("030c21ec-8635-48e3-af7e-68fda450dace");

    public static readonly ClassEntity Object = CreatePredefined("Object", ObjectId, null);
    public static readonly ClassEntity String = CreatePredefined("String", StringId, Object);
    public static readonly ClassEntity Delegate = CreatePredefined("Delegate", DelegateId, Object);
    public static readonly ClassEntity Dynamic = CreatePredefined("Dynamic", DynamicId, Object);
    public static readonly ClassEntity Type = CreatePredefined("Type", TypeId, null);

    static PredefinedClassEntities()
    {
        Object.MethodImplementations = PredefinedMethodEntities.ObjectMethodsForSeed;
    }

    private static ClassEntity CreatePredefined(string name, Guid id, ClassEntity? baseClass) =>
        new()
        {
            Id = id,
            Name = name,
            BaseNamespaceId = PredefinedNamespaceEntities.System.Id,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = baseClass,
            BaseClassId = baseClass?.Id,
            Attributes = [],
            MethodImplementations = []
        };

    public static object ToSeedModel(this ClassEntity source) => new
    {
        source.Id,
        source.Name,
        source.Inheritance,
        BaseClassId = source.BaseClass?.Id,
        source.BaseNamespaceId
    };
}
