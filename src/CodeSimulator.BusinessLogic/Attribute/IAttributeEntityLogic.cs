using CodeSimulator.BusinessLogic.Attribute.Entities;

namespace CodeSimulator.BusinessLogic.Attribute;

public interface IAttributeEntityLogic
{
    AttributeEntity Create(CreateAttributeEntityArgs args, string className);
    AttributeEntity Update(CreateAttributeEntityArgs args, string idAttribute);
    void Delete(string idAttribute);
    AttributeEntity GetById(string idAttribute);
    List<AttributeEntity> GetAllAttributes(string classEntityId);
}
