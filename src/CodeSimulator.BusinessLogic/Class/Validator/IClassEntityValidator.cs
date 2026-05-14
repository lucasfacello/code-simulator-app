using CodeSimulator.BusinessLogic.Class.Entities;

namespace CodeSimulator.BusinessLogic.Class.Validator;

public interface IClassEntityValidator
{
    void CreateValidations(CreateClassEntityArgs args);
    void UpdateValidations(CreateClassEntityArgs args, string classEntityId);
    void DeleteValidations(string classEntityId);
    void GetAllValidations(string classEntityName);
    void EnsureClassEntityExistsById(Guid classEntityId);
    void InheritInterfaceValidations(string classEntityId, InheritInterfaceArgs args);
}
