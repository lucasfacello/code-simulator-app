using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.Attribute;

public interface IAttributeEntityRepository
    : IRepository<AttributeEntity>
{
    AttributeEntity GetAttributeByIdWithDataType(Guid id);
}
