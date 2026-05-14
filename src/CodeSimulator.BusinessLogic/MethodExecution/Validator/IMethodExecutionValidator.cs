using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.MethodExecution.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodExecution.Validator;

public interface IMethodExecutionValidator
{
    void ExecuteValidations(MethodImplementationEntity methodImplementationToExecute,
        ClassEntity classReference, ClassEntity classObject);
    void ValidateParameterInstances(MethodImplementationEntity method,
        List<ExecuteParameterInstance> parameterInstances);
}
