using CodeSimulator.BusinessLogic.Namespace.Entities;

namespace CodeSimulator.BusinessLogic.Namespace;

public interface INamespaceEntityLogic
{
    Guid Create(CreateNamespaceEntityArgs args);
    NamespaceEntity? GetNamespaceByName(string name);
    List<NamespaceEntity> GetAll();
}
