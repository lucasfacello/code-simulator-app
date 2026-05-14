using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.Repository;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence;

public class NamespaceEntityRepository(CodeSimulatorDbContext dbContext)
    : RepositoryBase<NamespaceEntity>(dbContext), INamespaceEntityRepository
{
    public NamespaceEntity GetNamespaceByName(string name)
    {
        return dbContext.NamespaceEntities
            .FirstOrDefault(n => n.Name == name);
    }

    public NamespaceEntity GetNamespaceById(Guid id)
    {
        return dbContext.NamespaceEntities
            .FirstOrDefault(n => n.Id == id);
    }

    public List<NamespaceEntity> GetAllWithBaseNamespace()
    {
        return dbContext.NamespaceEntities
            .Include(n => n.BaseNamespace)
            .ToList();
    }
}
