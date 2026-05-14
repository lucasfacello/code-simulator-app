using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Namespace.Validator;

namespace CodeSimulator.BusinessLogic.Namespace;

public sealed class NamespaceEntityLogic(
    INamespaceEntityRepository namespaceEntityRepository,
    INamespaceEntityValidator validator)
    : INamespaceEntityLogic
{
    public Guid Create(CreateNamespaceEntityArgs args)
    {
        validator.CreateValidations(args);

        var baseNamespace = GetNamespaceByName(args.BaseNamespaceName);

        var namespaceEntity = new NamespaceEntity
        {
            Name = args.Name,
            BaseNamespaceId = baseNamespace?.Id,
            BaseNamespace = baseNamespace
        };

        namespaceEntityRepository.Create(namespaceEntity);
        SaveChanges();

        return namespaceEntity.Id;
    }

    private void SaveChanges()
    {
        namespaceEntityRepository.SaveChanges();
    }

    public NamespaceEntity? GetNamespaceByName(string name)
    {
        return string.IsNullOrWhiteSpace(name)
            ? null
            : namespaceEntityRepository.GetNamespaceByName(name);
    }

    public NamespaceEntity GetNamespaceById(Guid id)
    {
        return namespaceEntityRepository.GetNamespaceById(id);
    }

    public List<NamespaceEntity> GetAll()
    {
        return namespaceEntityRepository.GetAllWithBaseNamespace();
    }
}
