using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.Validator;

public interface IMethodImplementationEntityValidator
{
    void CreateMethodValidations(CreateMethodImplementationEntityArgs args, string className);
    void DeleteMethodValidations(string methodEntityId);
    void AssociateMethodsValidator(MethodImplementationEntity parentMethodImplementation, MethodImplementationEntity childMethodImplementation);
    void ValidateFormOfInvokation(MethodAssociationEntity association);
    bool InheritsFrom(ClassEntity parentClass, ClassEntity childClass);
    void CreateParameterValidations(ParameterEntity parameter, Guid methodImplementationId);
}
