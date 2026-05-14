using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.Interface;

public interface IInterfaceEntityRepository
    : IRepository<InterfaceEntity>
{
    InterfaceEntity GetInterfaceByName(string name);
    InterfaceEntity GetInterfaceByNameWithMethodSignatures(string name);
    bool IsInterfaceInheritedByAnyClass(Guid interfaceEntityId);
    InterfaceEntity GetInterfaceByIdWithMethodSignatures(Guid interfaceEntityId);
    List<InterfaceEntity> GetAllWithNamespace();
}
