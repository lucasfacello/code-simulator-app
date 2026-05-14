using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.BusinessLogic.MethodSignature.Validator;

public sealed class MethodSignatureEntityValidator(
    IMethodSignatureEntityRepository methodSignatureEntityRepository,
    IInterfaceEntityRepository interfaceEntityRepository)
    : IMethodSignatureEntityValidator
{
    public void CreateValidations(CreateMethodSignatureEntityArgs args, string interfaceAssociatedEntityId)
    {
        EnsureInterfaceExists(Guid.Parse(interfaceAssociatedEntityId));
        EnsureMethodDoesNotExistInInterface(args.Name, interfaceAssociatedEntityId);
    }

    public void DeleteValidations(string methodSignatureId)
    {
        EnsureMethodSignatureExists(methodSignatureId);
        EnsureMethodSignatureIsNotPredefined(methodSignatureId);
    }

    public void EnsureMethodSignatureExists(string methodSignatureId)
    {
        if(methodSignatureEntityRepository.Exists(m =>
               m.Id.ToString().Equals(methodSignatureId, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        throw new EntityNotFoundException($"Method Signature with ID '{methodSignatureId}' was not found.");
    }

    private void EnsureMethodDoesNotExistInInterface(string methodName, string interfaceAssociatedEntityId)
    {
        var interfaceEntity = interfaceEntityRepository.GetById(Guid.Parse(interfaceAssociatedEntityId));

        var methodSignatures = methodSignatureEntityRepository
            .GetAllWithParameters()
            .Where(m =>
                m.InterfaceAssociatedId.HasValue &&
                m.InterfaceAssociatedId == interfaceEntity.Id)
            .ToList();

        var exists = methodSignatures.Any(m =>
            m.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase) &&
            m.Parameters.Count == 0);

        if(exists)
        {
            throw new EntityAlreadyExistsException($"Method '{methodName}' already exists in interface '{interfaceEntity.Name}'.");
        }
    }

    private void EnsureInterfaceExists(Guid interfaceAssociatedEntityId)
    {
        if(!interfaceEntityRepository.Exists(i => i.Id == interfaceAssociatedEntityId))
        {
            throw new EntityNotFoundException($"Interface with ID '{interfaceAssociatedEntityId}' was not found.");
        }
    }

    private void EnsureMethodSignatureIsNotPredefined(string methodSignatureId)
    {
        var methodSignature = methodSignatureEntityRepository.GetById(Guid.Parse(methodSignatureId));

        if(PredefinedMethodEntities.ObjectMethodsForSeed.Any(m =>
               m.MethodSignatureId == methodSignature.Id))
        {
            throw new InvalidOperationException($"Method '{methodSignature.Name}' is predefined and cannot be deleted.");
        }
    }
}
