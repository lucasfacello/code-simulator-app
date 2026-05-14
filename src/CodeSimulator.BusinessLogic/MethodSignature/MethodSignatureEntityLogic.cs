using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Validators;

namespace CodeSimulator.BusinessLogic.MethodSignature;

public sealed class MethodSignatureEntityLogic(
    IMethodSignatureEntityRepository methodSignatureEntityRepository,
    IDataTypeEntityLogic dataTypeEntityLogic,
    IEntityValidators entityValidators)
    : IMethodSignatureEntityLogic
{
    public Guid Create(CreateMethodSignatureEntityArgs args, string interfaceAssociatedEntityId)
    {
        entityValidators.MethodSignature.CreateValidations(args, interfaceAssociatedEntityId);

        var returnType = dataTypeEntityLogic.GetDataTypeByNameWithVoid(args.ReturnTypeName);

        var methodSignature = new MethodSignatureEntity
        {
            Name = args.Name,
            ReturnTypeId = returnType.Id,
            ReturnType = returnType,
            InterfaceAssociatedId = Guid.Parse(interfaceAssociatedEntityId)
        };

        methodSignatureEntityRepository.Create(methodSignature);
        SaveChanges();

        return methodSignature.Id;
    }

    public Guid Create(CreateMethodSignatureEntityArgs args)
    {
        var returnType = dataTypeEntityLogic.GetDataTypeByNameWithVoid(args.ReturnTypeName);

        var methodSignature = new MethodSignatureEntity
        {
            Name = args.Name,
            ReturnTypeId = returnType.Id,
            ReturnType = returnType,
        };

        methodSignatureEntityRepository.Create(methodSignature);

        return methodSignature.Id;
    }

    public void Delete(string methodSignatureId)
    {
        entityValidators.MethodSignature.DeleteValidations(methodSignatureId);

        var methodSignatureToDelete = GetMethodSignatureById(Guid.Parse(methodSignatureId));

        EnsureMethodImplementationCanBeDeletedIfNeeded(methodSignatureToDelete.MethodImplementationId);

        methodSignatureEntityRepository.Delete(methodSignatureToDelete);
        SaveChanges();
    }

    public MethodSignatureEntity GetMethodSignatureById(Guid methodSignatureId)
    {
        return methodSignatureEntityRepository.GetById(methodSignatureId);
    }

    public MethodSignatureEntity GetMethodSignatureByIdWithParameters(Guid methodSignatureId)
    {
        entityValidators.MethodSignature.EnsureMethodSignatureExists(methodSignatureId.ToString());

        return methodSignatureEntityRepository.GetByIdWithParameters(methodSignatureId);
    }

    public void SaveChanges()
    {
        methodSignatureEntityRepository.SaveChanges();
    }

    private void EnsureMethodImplementationCanBeDeletedIfNeeded(Guid? methodImplementationId)
    {
        if(methodImplementationId is not { } nonNullId)
        {
            return;
        }

        entityValidators.MethodImplementation.DeleteMethodValidations(nonNullId.ToString());
    }
}
