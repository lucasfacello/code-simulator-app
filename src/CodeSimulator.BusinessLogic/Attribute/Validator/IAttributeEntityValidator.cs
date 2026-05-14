using CodeSimulator.BusinessLogic.Attribute.Entities;

namespace CodeSimulator.BusinessLogic.Attribute.Validator;

public interface IAttributeEntityValidator
{
    void CreateValidator(CreateAttributeEntityArgs args, string className);
    void UpdateValidator(CreateAttributeEntityArgs args, string attributeId);
    void DeleteValidator(string attributeId);
}
