using CodeSimulator.BusinessLogic.Namespace.Entities;

namespace CodeSimulator.BusinessLogic.Namespace.Validator;

public interface INamespaceEntityValidator
{
    void CreateValidations(CreateNamespaceEntityArgs args);
}
