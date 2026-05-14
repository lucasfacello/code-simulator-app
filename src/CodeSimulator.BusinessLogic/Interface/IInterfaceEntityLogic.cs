using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.BusinessLogic.Interface;

public interface IInterfaceEntityLogic
{
    Guid Create(CreateInterfaceEntityArgs args);
    void Delete(string interfaceEntityId);
    Guid AddMethodSignature(CreateMethodSignatureEntityArgs args, string interfaceEntityId);
    InterfaceEntity GetInterfaceByName(string name);
    List<InterfaceEntity> GetAll();
    List<MethodSignatureEntity> GetAllMethodSignatures(string interfaceEntityId);
}
