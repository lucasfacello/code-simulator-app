using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.Class;

public interface IClassEntityLogic
{
    void SaveChanges();
    ClassEntity Create(CreateClassEntityArgs args);
    ClassEntity GetClassByName(string name);
    ClassEntity GetClassByIdWithMethods(string id);
    ClassEntity GetClassById(string id);
    ClassEntity GetClassByIdWithBaseClassAndBaseNamespace(string classId);
    void Delete(string classEntityId);
    List<ClassEntity> GetAll();
    List<ClassEntity> GetAllClassesWithBaseClassAndBaseNamespace();
    void Update(CreateClassEntityArgs args, string classEntityName);
    List<AttributeEntity> GetAllAttributes(string classEntityName);
    List<MethodImplementationEntity> GetAllMethods(string classEntityName);
    void ValidateUpdate(ClassEntity classEntity);
    void InheritInterface(string classEntityId, InheritInterfaceArgs args);
}
