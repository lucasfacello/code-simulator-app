using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.Parameter.Validator;

public interface IParameterEntityValidator
{
    void CreateParameterValidations(ParameterEntity args, MethodSignatureEntity methodSignature);
}
