using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.Repository;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence;

public class MethodImplementationEntityRepository(CodeSimulatorDbContext dbContext)
    : RepositoryBase<MethodImplementationEntity>(dbContext), IMethodImplementationEntityRepository
{
    public MethodImplementationEntity GetMethodById(Guid methodEntityId)
    {
        return dbContext.MethodImplementationEntities
            .Include(m => m.MethodSignature)
                .ThenInclude(m => m.ReturnType)
            .Include(m => m.ParentAssociations)
                .ThenInclude(a => a.ParentMethodImplementation)
            .Include(m => m.ChildAssociations)
                .ThenInclude(a => a.ChildMethodImplementation)
                    .ThenInclude(c => c.ClassAssociated)
            .Include(m => m.ClassAssociated)
                .ThenInclude(c => c.Attributes)
                    .ThenInclude(a => a.DataType)
            .Include(m => m.LocalVariables)
                .ThenInclude(l => l.DataType)
            .Include(m => m.MethodSignature)
                .ThenInclude(ms => ms.Parameters)
                    .ThenInclude(p => p.DataType)
            .Include(m => m.ClassAssociated)
                .ThenInclude(c => c.MethodImplementations)
                    .ThenInclude(m => m.MethodSignature)
            .FirstOrDefault(x => x.Id == methodEntityId);
    }

    public List<MethodImplementationEntity> GetAllMethodsWithParameters()
    {
        return dbContext.MethodImplementationEntities
            .Include(m => m.MethodSignature)
                .ThenInclude(ms => ms.Parameters)
                    .ThenInclude(p => p.DataType)
            .ToList();
    }

    public List<MethodImplementationEntity> GetAllMethodsWithLocalVariables()
    {
        return dbContext.MethodImplementationEntities
            .Include(m => m.LocalVariables)
            .ThenInclude(l => l.DataType)
            .ToList();
    }

    public void CreateAssociation(MethodAssociationEntity associationEntity)
    {
        dbContext.MethodAssociations.Add(associationEntity);
    }
}
