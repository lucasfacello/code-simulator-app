using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.Repository;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence;

public class MethodSignatureEntityRepository(CodeSimulatorDbContext dbContext)
    : RepositoryBase<MethodSignatureEntity>(dbContext), IMethodSignatureEntityRepository
{
    public MethodSignatureEntity GetByIdWithParameters(Guid methodSignatureId)
    {
        return dbContext.MethodSignatureEntities
            .Include(ms => ms.Parameters)
            .FirstOrDefault(ms => ms.Id == methodSignatureId);
    }

    public List<MethodSignatureEntity> GetAllWithParameters()
    {
        return dbContext.MethodSignatureEntities
            .Include(ms => ms.Parameters)
            .ToList();
    }
}
