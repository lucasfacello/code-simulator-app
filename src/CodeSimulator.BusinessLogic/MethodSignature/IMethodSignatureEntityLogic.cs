using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.BusinessLogic.MethodSignature;

public interface IMethodSignatureEntityLogic
{
    Guid Create(CreateMethodSignatureEntityArgs args, string interfaceEntityId);
    Guid Create(CreateMethodSignatureEntityArgs args);
    void Delete(string methodSignatureId);
    MethodSignatureEntity GetMethodSignatureById(Guid methodSignatureId);
    MethodSignatureEntity GetMethodSignatureByIdWithParameters(Guid methodSignatureId);
    void SaveChanges();
}
