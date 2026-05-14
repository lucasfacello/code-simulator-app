using CodeSimulator.BusinessLogic.Interface.Entities;

namespace CodeSimulator.BusinessLogic.Interface.Validator;

public interface IInterfaceEntityValidator
{
    void CreateValidations(CreateInterfaceEntityArgs args);
    void DeleteValidations(Guid interfaceEntityId);
    void EnsureInterfaceExists(Guid interfaceEntityId);
}
