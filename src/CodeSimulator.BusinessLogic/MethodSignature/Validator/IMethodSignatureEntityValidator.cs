using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.BusinessLogic.MethodSignature.Validator;

public interface IMethodSignatureEntityValidator
{
    void CreateValidations(CreateMethodSignatureEntityArgs args, string interfaceAssociatedEntityId);
    void DeleteValidations(string methodSignatureId);
    void EnsureMethodSignatureExists(string methodSignatureId);
}
