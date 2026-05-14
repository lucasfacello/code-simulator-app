using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation;

public interface IMethodImplementationEntityLogic
{
    MethodImplementationEntity Create(CreateMethodImplementationEntityArgs args, string className);
    MethodImplementationEntity GetMethodById(string methodEntityId);
    void AssociateMethod(string parentMethodEntityId, string sonMethodEntityId);
    List<MethodImplementationEntity> GetAllMethods(string classEntityId);
}
