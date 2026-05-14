using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.LocalVariable.Validator;

public interface ILocalVariableEntityValidator
{
    void CreateLocalVariableValidations(CreateLocalVariableEntityArgs args, MethodImplementationEntity methodImplementationId);
}
