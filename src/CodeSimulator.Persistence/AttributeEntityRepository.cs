using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.Repository;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence;

public class AttributeEntityRepository(CodeSimulatorDbContext dbContext)
    : RepositoryBase<AttributeEntity>(dbContext), IAttributeEntityRepository
{
    public AttributeEntity GetAttributeByIdWithDataType(Guid id)
    {
        return dbContext.AttributeEntities
            .Include(a => a.DataType)
            .Include(a => a.ClassAssociated)
            .FirstOrDefault(x => x.Id == id);
    }
}
