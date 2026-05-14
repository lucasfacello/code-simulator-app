using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.Class;

public interface IClassEntityRepository
    : IRepository<ClassEntity>
{
    ClassEntity GetClassByName(string name);
    ClassEntity GetClassByIdWithAttributes(Guid id);
    ClassEntity GetClassByIdWithMethods(Guid id);
    ClassEntity GetClassByIdWithBaseClassAndBaseNamespace(Guid id);
    ClassEntity GetClassByNameWithAttributesAndMethods(string name);
    ClassEntity GetClassByNameWithMethods(string name);
    List<ClassEntity> GetAllClassesWithBaseClassAndBaseNamespace();
    List<ClassEntity> GetAllClassesWithAllMethodsAndParameters();
    List<ClassEntity> GetAllClassesWithAllAttributes();
    ClassEntity GetClassByIdWithMethodImplementations(Guid id);
    ClassEntity GetClassByIdWithInheritedInterfaces(Guid id);
    ClassEntity GetClassByIdWithInheritedInterfacesAndSignatures(Guid id);
}
