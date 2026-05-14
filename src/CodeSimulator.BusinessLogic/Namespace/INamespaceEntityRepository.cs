using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.Namespace;

public interface INamespaceEntityRepository
    : IRepository<NamespaceEntity>
{
    NamespaceEntity GetNamespaceByName(string name);
    NamespaceEntity GetNamespaceById(Guid id);
    List<NamespaceEntity> GetAllWithBaseNamespace();
}
