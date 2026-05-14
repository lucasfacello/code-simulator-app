using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Validators;

namespace CodeSimulator.BusinessLogic.Class;

public sealed class ClassEntityLogic(
    IClassEntityRepository classEntityRepository,
    INamespaceEntityLogic namespaceEntityLogic,
    IInterfaceEntityLogic interfaceEntityLogic,
    IEntityValidators validator)
    : IClassEntityLogic
{
    public void SaveChanges()
    {
        classEntityRepository.SaveChanges();
    }

    public ClassEntity Create(CreateClassEntityArgs args)
    {
        validator.Class.CreateValidations(args);

        var baseClass = GetClassByName(args.BaseClassName);
        var baseNamespace = namespaceEntityLogic.GetNamespaceByName(args.BaseNamespaceName);

        var classEntity = new ClassEntity
        {
            Name = args.Name,
            Inheritance = args.Inheritance,
            BaseClass = baseClass,
            BaseClassId = baseClass.Id,
            BaseNamespace = baseNamespace,
            BaseNamespaceId = baseNamespace!.Id
        };

        classEntityRepository.Create(classEntity);
        SaveChanges();

        return classEntity;
    }

    public void Delete(string classEntityId)
    {
        validator.Class.DeleteValidations(classEntityId);

        var classEntity = GetClassById(classEntityId);

        ValidateAttributesAndMethodsCanBeDeleted(classEntity.Name);

        classEntityRepository.Delete(classEntity);
        SaveChanges();
    }

    public List<ClassEntity> GetAllClassesWithBaseClassAndBaseNamespace()
    {
        return classEntityRepository.GetAllClassesWithBaseClassAndBaseNamespace();
    }

    public void Update(CreateClassEntityArgs args, string classEntityId)
    {
        validator.Class.UpdateValidations(args, classEntityId);

        var classEntity = classEntityRepository.GetById(Guid.Parse(classEntityId));
        var baseClass = GetClassByName(args.BaseClassName);

        classEntity.Name = args.Name;
        classEntity.Inheritance = args.Inheritance;
        classEntity.BaseClass = baseClass;
        classEntity.BaseClassId = baseClass.Id;

        classEntityRepository.Update(classEntity);
        SaveChanges();
    }

    public List<ClassEntity> GetAll()
    {
        return classEntityRepository.GetAll();
    }

    public List<AttributeEntity> GetAllAttributes(string classEntityId)
    {
        validator.Class.GetAllValidations(classEntityId);

        var classEntity = GetClassByIdWithAttributes(classEntityId);

        return classEntity.Attributes;
    }

    public List<MethodImplementationEntity> GetAllMethods(string classEntityId)
    {
        validator.Class.GetAllValidations(classEntityId);

        var classEntity = GetClassByIdWithMethods(Guid.Parse(classEntityId));

        return classEntity.MethodImplementations;
    }

    public ClassEntity GetClassByName(string name)
    {
        return classEntityRepository.GetClassByName(name);
    }

    public ClassEntity GetClassByIdWithMethods(string id)
    {
        return classEntityRepository.GetClassByIdWithMethods(Guid.Parse(id));
    }

    public ClassEntity GetClassById(string id)
    {
        return classEntityRepository.GetById(Guid.Parse(id));
    }

    public ClassEntity GetClassByIdWithBaseClassAndBaseNamespace(string classId)
    {
        return classEntityRepository.GetClassByIdWithBaseClassAndBaseNamespace(Guid.Parse(classId));
    }

    public void ValidateUpdate(ClassEntity classEntity)
    {
        var args = new CreateClassEntityArgs(
            classEntity.Name,
            classEntity.Inheritance.ToString(),
            classEntity.BaseClass.Name,
            classEntity.BaseNamespace.Name);

        try
        {
            validator.Class.UpdateValidations(args, classEntity.Id.ToString());
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException(
                    $"Cannot add abstract method to class '{classEntity.Name}' because: {ex.Message}");
        }
    }

    public void InheritInterface(string classEntityId, InheritInterfaceArgs args)
    {
        validator.Class.InheritInterfaceValidations(classEntityId, args);

        var classEntity = classEntityRepository.GetById(Guid.Parse(classEntityId));
        var interfaceEntity = interfaceEntityLogic.GetInterfaceByName(args.InterfaceName);

        classEntity.InheritedInterfaces.Add(interfaceEntity);
        classEntityRepository.Update(classEntity);
        SaveChanges();
    }

    private ClassEntity GetClassByIdWithMethods(Guid classEntityId)
    {
        validator.Class.EnsureClassEntityExistsById(classEntityId);
        return classEntityRepository.GetClassByIdWithMethods(classEntityId);
    }

    private ClassEntity GetClassByIdWithAttributes(string id)
    {
        return classEntityRepository.GetClassByIdWithAttributes(Guid.Parse(id));
    }

    private ClassEntity GetClassByNameWithAttributesAndMethods(string name)
    {
        return classEntityRepository.GetClassByNameWithAttributesAndMethods(name);
    }

    private void ValidateAttributesAndMethodsCanBeDeleted(string classEntityName)
    {
        var classEntity = GetClassByNameWithAttributesAndMethods(classEntityName);

        try
        {
            foreach(var attribute in classEntity.Attributes)
            {
                validator.Attribute.DeleteValidator(attribute.Id.ToString());
            }

            foreach(var method in classEntity.MethodImplementations)
            {
                validator.MethodImplementation.DeleteMethodValidations(method.Id.ToString());
            }
        }
        catch(Exception ex)
        {
            throw new BusinessLogicException(
                $"Cannot delete class '{classEntityName}' because: {ex.Message}", ex);
        }
    }
}
