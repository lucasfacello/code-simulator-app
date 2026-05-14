using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.Parameter.Validator;

public sealed class ParameterEntityValidator(
    IMethodImplementationEntityValidator methodImplementationValidator)
    : IParameterEntityValidator
{
    public void CreateParameterValidations(ParameterEntity parameter, MethodSignatureEntity methodSignature)
    {
        EnsureParameterNameIsUnique(parameter.Name, methodSignature);

        if(methodSignature.MethodImplementationId is not null)
        {
            methodImplementationValidator.CreateParameterValidations(
                parameter, methodSignature.MethodImplementationId.Value);
        }
    }

    private static void EnsureParameterNameIsUnique(string name, MethodSignatureEntity method)
    {
        var nameExists = method.Parameters
            .Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if(nameExists)
        {
            throw new InvalidOperationException(
                $"Parameter with name '{name}' already exists in method '{method.Name}'.");
        }
    }
}
