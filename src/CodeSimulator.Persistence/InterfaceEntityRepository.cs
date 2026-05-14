using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.Repository;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence;

public sealed class InterfaceEntityRepository(CodeSimulatorDbContext dbContext)
    : RepositoryBase<InterfaceEntity>(dbContext), IInterfaceEntityRepository
{
    public InterfaceEntity GetInterfaceByName(string name)
    {
        return dbContext.InterfaceEntities
            .FirstOrDefault(x => x.Name.Equals(name));
    }

    public InterfaceEntity GetInterfaceByNameWithMethodSignatures(string name)
    {
        return dbContext.InterfaceEntities
            .Include(x => x.MethodSignatures)
                .ThenInclude(ms => ms.Parameters)
            .FirstOrDefault(x => x.Name.Equals(name));
    }

    public bool IsInterfaceInheritedByAnyClass(Guid interfaceEntityId)
    {
        return dbContext.ClassEntities
            .Any(x => x.InheritedInterfaces.Any(i => i.Id == interfaceEntityId));
    }

    public InterfaceEntity GetInterfaceByIdWithMethodSignatures(Guid interfaceEntityId)
    {
        return dbContext.InterfaceEntities
            .Include(x => x.MethodSignatures)
                .ThenInclude(ms => ms.Parameters)
                    .ThenInclude(p => p.DataType)
            .Include(x => x.MethodSignatures)
                .ThenInclude(ms => ms.ReturnType)
            .FirstOrDefault(x => x.Id == interfaceEntityId);
    }

    public List<InterfaceEntity> GetAllWithNamespace()
    {
        return dbContext.InterfaceEntities
            .Include(x => x.BaseNamespace)
            .ToList();
    }
}
