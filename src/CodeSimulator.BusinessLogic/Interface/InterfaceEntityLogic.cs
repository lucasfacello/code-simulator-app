using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.Interface.Validator;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace;

namespace CodeSimulator.BusinessLogic.Interface;

public sealed class InterfaceEntityLogic(IInterfaceEntityRepository interfaceEntityRepository,
    INamespaceEntityLogic namespaceEntityLogic,
    IMethodSignatureEntityLogic methodSignatureEntityLogic,
    IInterfaceEntityValidator interfaceEntityValidator)
    : IInterfaceEntityLogic
{
    public Guid Create(CreateInterfaceEntityArgs args)
    {
        interfaceEntityValidator.CreateValidations(args);

        var baseNamespace = namespaceEntityLogic.GetNamespaceByName(args.BaseNamespaceName);

        var interfaceEntity = new InterfaceEntity
        {
            Name = args.Name,
            BaseNamespace = baseNamespace,
            BaseNamespaceId = baseNamespace.Id
        };

        interfaceEntityRepository.Create(interfaceEntity);
        SaveChanges();

        return interfaceEntity.Id;
    }

    public Guid AddMethodSignature(CreateMethodSignatureEntityArgs args, string interfaceEntityId)
    {
        return methodSignatureEntityLogic.Create(args, interfaceEntityId);
    }

    public InterfaceEntity GetInterfaceByName(string name)
    {
        return interfaceEntityRepository.GetInterfaceByName(name);
    }

    public void Delete(string interfaceEntityId)
    {
        interfaceEntityValidator.DeleteValidations(Guid.Parse(interfaceEntityId));

        var interfaceEntity = interfaceEntityRepository.GetById(Guid.Parse(interfaceEntityId));

        interfaceEntityRepository.Delete(interfaceEntity);
        SaveChanges();
    }

    public List<InterfaceEntity> GetAll()
    {
        return interfaceEntityRepository.GetAllWithNamespace();
    }

    public List<MethodSignatureEntity> GetAllMethodSignatures(string interfaceEntityId)
    {
        var interfaceEntityIdGuid = Guid.Parse(interfaceEntityId);
        interfaceEntityValidator.EnsureInterfaceExists(interfaceEntityIdGuid);
        var interfaceEntity = interfaceEntityRepository.GetInterfaceByIdWithMethodSignatures(interfaceEntityIdGuid);

        return interfaceEntity.MethodSignatures;
    }

    private void SaveChanges()
    {
        interfaceEntityRepository.SaveChanges();
    }
}
