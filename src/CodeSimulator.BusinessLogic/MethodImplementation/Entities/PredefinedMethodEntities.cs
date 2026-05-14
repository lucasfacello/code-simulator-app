using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.Entities;

public static class PredefinedMethodEntities
{
    private sealed record PredefinedMethod(MethodImplementationEntity methodImplementation, MethodSignatureEntity signature);

    private static readonly List<PredefinedMethod> ObjectMethodDefinitions =
    [
        CreateMethodWithSignature("00000000-0000-0000-0000-000000000111", "01000000-0000-0000-0000-000000000111", "Equals", PredefinedPrimitiveTypeEntities.Bool.Id, MethodInheritanceType.Regular, Accessibility.Public),
        CreateMethodWithSignature("00000000-0000-0000-0000-000000000112", "01000000-0000-0000-0000-000000000112", "Equals", PredefinedPrimitiveTypeEntities.Bool.Id, MethodInheritanceType.Regular, Accessibility.Public),
        CreateMethodWithSignature("00000000-0000-0000-0000-000000000113", "01000000-0000-0000-0000-000000000113", "Finalize", PredefinedPrimitiveTypeEntities.Void.Id, MethodInheritanceType.Regular, Accessibility.Protected),
        CreateMethodWithSignature("00000000-0000-0000-0000-000000000114", "01000000-0000-0000-0000-000000000114", "GetHashCode", PredefinedPrimitiveTypeEntities.Int.Id, MethodInheritanceType.Regular, Accessibility.Public),
        CreateMethodWithSignature("00000000-0000-0000-0000-000000000115", "01000000-0000-0000-0000-000000000115", "GetType", PredefinedClassEntities.Type.Id, MethodInheritanceType.Regular, Accessibility.Public),
        CreateMethodWithSignature("00000000-0000-0000-0000-000000000116", "01000000-0000-0000-0000-000000000116", "MemberwiseClone", PredefinedClassEntities.Object.Id, MethodInheritanceType.Regular, Accessibility.Protected),
        CreateMethodWithSignature("00000000-0000-0000-0000-000000000117", "01000000-0000-0000-0000-000000000117", "ReferenceEquals", PredefinedPrimitiveTypeEntities.Bool.Id, MethodInheritanceType.Regular, Accessibility.Public),
        CreateMethodWithSignature("00000000-0000-0000-0000-000000000118", "01000000-0000-0000-0000-000000000118", "ToString", PredefinedClassEntities.String.Id, MethodInheritanceType.Regular, Accessibility.Public)
    ];

    public static readonly List<MethodImplementationEntity> ObjectMethodsForSeed =
        ObjectMethodDefinitions.Select(pm => pm.methodImplementation).ToList();

    public static readonly List<MethodSignatureEntity> ObjectMethodSignaturesForSeed =
        ObjectMethodDefinitions.Select(pm => pm.signature).ToList();

    public static readonly List<ParameterEntity> ObjectMethodParametersForSeed =
    [
        CreateParameter("00000000-0000-0000-0000-000000000101", "01000000-0000-0000-0000-000000000111", "obj", PredefinedClassEntities.Object.Id),
        CreateParameter("00000000-0000-0000-0000-000000000102", "01000000-0000-0000-0000-000000000112", "objA", PredefinedClassEntities.Object.Id),
        CreateParameter("00000000-0000-0000-0000-000000000103", "01000000-0000-0000-0000-000000000112", "objB", PredefinedClassEntities.Object.Id),
        CreateParameter("00000000-0000-0000-0000-000000000104", "01000000-0000-0000-0000-000000000117", "objA", PredefinedClassEntities.Object.Id),
        CreateParameter("00000000-0000-0000-0000-000000000105", "01000000-0000-0000-0000-000000000117", "objB", PredefinedClassEntities.Object.Id)
    ];

    private static PredefinedMethod CreateMethodWithSignature(string implementationId, string signatureId, string name, Guid returnTypeId, MethodInheritanceType inheritance, Accessibility access)
    {
        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.Parse(signatureId),
            Name = name,
            ReturnTypeId = returnTypeId
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.Parse(implementationId),
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = PredefinedClassEntities.Object.Id,
            InheritanceType = inheritance,
            Access = access,
            Scope = MemberScope.Instance
        };

        methodSignature.MethodImplementation = method;
        methodSignature.MethodImplementationId = method.Id;

        return new PredefinedMethod(method, methodSignature);
    }

    private static ParameterEntity CreateParameter(string id, string methodSignatureId, string name, Guid dataTypeId)
    {
        return new ParameterEntity
        {
            Id = Guid.Parse(id),
            MethodSignatureAssociatedId = Guid.Parse(methodSignatureId),
            Name = name,
            DataTypeId = dataTypeId
        };
    }
}
