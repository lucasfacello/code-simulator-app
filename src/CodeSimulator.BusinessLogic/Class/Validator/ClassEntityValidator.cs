using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace;

namespace CodeSimulator.BusinessLogic.Class.Validator;

public sealed class ClassEntityValidator(
    IClassEntityRepository classEntityRepository,
    IAttributeEntityRepository attributeEntityRepository,
    IMethodImplementationEntityRepository methodImplementationEntityRepository,
    INamespaceEntityRepository namespaceEntityRepository,
    IInterfaceEntityRepository interfaceEntityRepository)
    : IClassEntityValidator
{
    public void CreateValidations(CreateClassEntityArgs args)
    {
        EnsureClassEntityDoesNotExist(args.Name);
        EnsureBaseClassExists(args.BaseClassName);
        EnsureBaseNamespaceExists(args.BaseNamespaceName);
        EnsureBaseClassIsNotSealed(args.BaseClassName);
        EnsureAbstractClassDoesNotInheritConcrete(args);
    }

    public void DeleteValidations(string classEntityId)
    {
        var parsedId = Guid.Parse(classEntityId);

        EnsureClassEntityExistsById(parsedId);
        EnsureClassEntityIsNotPredefined(parsedId);
        EnsureClassEntityIsNotInherited(parsedId);

        var classEntity = classEntityRepository.GetById(parsedId);

        EnsureClassEntityIsNotUsedAsAttributeType(classEntity);
        EnsureClassEntityIsNotUsedAsMethodReturn(classEntity);
        EnsureClassEntityIsNotUsedAsParameterType(classEntity);
        EnsureClassEntityIsNotUsedAsLocalVariableType(classEntity);
    }

    public void UpdateValidations(CreateClassEntityArgs args, string classEntityId)
    {
        var parsedId = Guid.Parse(classEntityId);

        EnsureClassEntityExistsById(parsedId);
        EnsureClassEntityIsNotPredefined(parsedId);
        EnsureClassEntityIsNotInherited(parsedId);
        EnsureClassEntityNameIsUnique(args.Name, classEntityId);

        EnsureBaseClassExists(args.BaseClassName);
        EnsureBaseClassIsNotSealed(args.BaseClassName);
        EnsureAbstractClassDoesNotInheritConcrete(args);
        EnsureNoInheritanceCycle(classEntityId, args.BaseClassName);

        var classEntity = classEntityRepository.GetById(Guid.Parse(classEntityId));

        EnsureClassEntityIsNotUsedAsAttributeType(classEntity);
        EnsureClassEntityIsNotUsedAsMethodReturn(classEntity);
        EnsureClassEntityIsNotUsedAsParameterType(classEntity);
        EnsureClassEntityIsNotUsedAsLocalVariableType(classEntity);
    }

    public void GetAllValidations(string classEntityId)
    {
        EnsureClassEntityExistsById(Guid.Parse(classEntityId));
    }

    public void InheritInterfaceValidations(string classEntityId, InheritInterfaceArgs args)
    {
        EnsureClassEntityExistsById(Guid.Parse(classEntityId));
        EnsureInterfaceEntityExistsByName(args.InterfaceName);
        EnsureMethodsInInterfaceAreImplementedInClass(Guid.Parse(classEntityId), args.InterfaceName);
        EnsureInterfaceIsNotAlreadyInheritedByClass(Guid.Parse(classEntityId), args.InterfaceName);
    }

    private void EnsureInterfaceIsNotAlreadyInheritedByClass(Guid classId, string interfaceName)
    {
        var classEntity = classEntityRepository.GetClassByIdWithInheritedInterfaces(classId);
        var interfaceEntity = interfaceEntityRepository.GetInterfaceByName(interfaceName);

        if(classEntity.InheritedInterfaces.Any(i =>
               i.Id == interfaceEntity.Id))
        {
            throw new BusinessLogicException(
                $"Class '{classEntity.Name}' already inherits from interface '{interfaceName}'.");
        }
    }

    private void EnsureMethodsInInterfaceAreImplementedInClass(Guid classId, string interfaceName)
    {
        var classEntity = classEntityRepository.GetClassByIdWithMethodImplementations(classId);
        var interfaceEntity = interfaceEntityRepository.GetInterfaceByNameWithMethodSignatures(interfaceName);

        foreach(var requiredMethod in from requiredMethod in interfaceEntity.MethodSignatures
                                      let isImplemented = classEntity.MethodImplementations
                                               .Select(m => m.MethodSignature)
                                               .Any(actual => MatchesSignature(actual, requiredMethod))
                                      where !isImplemented
                                      select requiredMethod)
        {
            throw new InvalidOperationException(
                $"Class '{classEntity.Name}' must implement method '{requiredMethod.Name}' from interface '{interfaceName}'.");
        }
    }

    private static bool MatchesSignature(MethodSignatureEntity a, MethodSignatureEntity b)
    {
        if(!a.Name.Equals(b.Name, StringComparison.Ordinal))
        {
            return false;
        }

        if(a.ReturnTypeId != b.ReturnTypeId)
        {
            return false;
        }

        if(a.Parameters.Count != b.Parameters.Count)
        {
            return false;
        }

        return !a.Parameters.Where((t, i) => t.DataTypeId != b.Parameters[i].DataTypeId).Any();
    }

    private void EnsureInterfaceEntityExistsByName(string name)
    {
        if(interfaceEntityRepository.Exists(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        throw new EntityNotFoundException($"Interface with name '{name}' was not found.");
    }

    public void EnsureClassEntityExistsById(Guid classId)
    {
        if(ClassExistsById(classId))
        {
            return;
        }

        throw new EntityNotFoundException($"Class with id '{classId}' was not found.");
    }

    private void EnsureClassEntityDoesNotExist(string name)
    {
        if(!ClassExistsByName(name))
        {
            return;
        }

        throw new EntityAlreadyExistsException($"Class with name '{name}' already exists.");
    }

    private void EnsureBaseClassExists(string baseClassName)
    {
        if(IsValidBaseClass(baseClassName))
        {
            return;
        }

        throw new EntityNotFoundException($"Base class '{baseClassName}' was not found.");
    }

    private void EnsureBaseClassIsNotSealed(string baseClassName)
    {
        var baseClass = classEntityRepository.GetClassByName(baseClassName);

        if(!IsSealed(baseClass))
        {
            return;
        }

        throw new InvalidOperationException($"Base class '{baseClassName}' is sealed and cannot be inherited.");
    }

    private void EnsureClassEntityIsNotInherited(Guid classEntityId)
    {
        if(!IsInheritedByOtherClass(classEntityId))
        {
            return;
        }

        var inheritingClass = GetInheritingClass(classEntityId);
        var classInheritated = classEntityRepository.GetById(classEntityId);

        throw new InvalidOperationException($"Class '{classInheritated.Name}' is inherited by class '{inheritingClass.Name}'.");
    }

    private void EnsureClassEntityNameIsUnique(string newName, string classEntityId)
    {
        var currentName = classEntityRepository
            .GetById(Guid.Parse(classEntityId))
            .Name;

        if(AreSameName(newName, currentName))
        {
            return;
        }

        EnsureClassEntityDoesNotExist(newName);
    }

    private static void EnsureClassEntityIsNotPredefined(Guid classEntityId)
    {
        if(!IsPredefinedClassId(classEntityId))
        {
            return;
        }

        throw new InvalidOperationException(
            $"Class cannot be deleted or modified because it is a predefined class.");
    }

    private void EnsureClassEntityIsNotUsedAsAttributeType(ClassEntity classEntity)
    {
        var attribute = attributeEntityRepository
            .GetAll()
            .Except(classEntity.Attributes)
            .FirstOrDefault(a => a.DataTypeId == classEntity.Id);

        if(attribute is null)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Cannot modify or delete class '{classEntity.Name}' because it is referenced as the type of attribute " +
            $"'{attribute.Name}' in class '{attribute.ClassAssociated.Name}'.");
    }

    private void EnsureClassEntityIsNotUsedAsMethodReturn(ClassEntity classEntity)
    {
        var method = methodImplementationEntityRepository
            .GetAllMethodsWithParameters()
            .Except(classEntity.MethodImplementations)
            .FirstOrDefault(m => m.MethodSignature.ReturnTypeId == classEntity.Id);

        if(method is null)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Cannot modify or delete class '{classEntity.Name}' because it is referenced as the return type of method " +
            $"'{method.MethodSignature.Name}' in class '{method.ClassAssociated.Name}'.");
    }

    private void EnsureClassEntityIsNotUsedAsParameterType(ClassEntity classEntity)
    {
        var method = methodImplementationEntityRepository
            .GetAllMethodsWithParameters()
            .Except(classEntity.MethodImplementations)
            .FirstOrDefault(m =>
                m.MethodSignature.Parameters.Any(p => p.DataTypeId == classEntity.Id));

        if(method is null)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Cannot modify or delete class '{classEntity.Name}' because it is referenced as the type of a parameter " +
            $"in method '{method.MethodSignature.Name}' in class '{method.ClassAssociated.Name}'.");
    }

    private void EnsureClassEntityIsNotUsedAsLocalVariableType(ClassEntity classEntity)
    {
        var method = methodImplementationEntityRepository
            .GetAllMethodsWithLocalVariables()
            .Except(classEntity.MethodImplementations)
            .FirstOrDefault(m => m.LocalVariables.Any(l => l.DataTypeId == classEntity.Id));

        if(method is null)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Cannot modify or delete class '{classEntity.Name}' because it is referenced as the type of a local variable " +
            $"in method '{method.MethodSignature.Name}' in class '{method.ClassAssociated.Name}'.");
    }

    private void EnsureNoInheritanceCycle(string classEntityId, string? baseClassName)
    {
        var classToValidate = classEntityRepository.GetById(Guid.Parse(classEntityId));
        var current = baseClassName;

        while(!string.IsNullOrWhiteSpace(current))
        {
            if(AreSameName(current, classToValidate.Name))
            {
                throw new InvalidOperationException(
                    $"Inheritance cycle detected: class '{classToValidate.Name}' would indirectly inherit from itself.");
            }

            current = classEntityRepository
                .GetClassByName(current)
                .BaseClass?.Name;
        }
    }

    private void EnsureAbstractClassDoesNotInheritConcrete(CreateClassEntityArgs args)
    {
        if(!IsAbstract(args))
        {
            return;
        }

        var baseClass = classEntityRepository.GetClassByName(args.BaseClassName);

        if(IsConcrete(baseClass) && !IsObject(baseClass))
        {
            throw new InvalidOperationException(
                $"An abstract class cannot inherit from a concrete class '{baseClass.Name}'.");
        }
    }

    private void EnsureBaseNamespaceExists(string baseNamespaceName)
    {
        if(NamespaceExistsByName(baseNamespaceName))
        {
            return;
        }

        throw new EntityNotFoundException($"Base namespace '{baseNamespaceName}' was not found.");
    }

    private static bool AreSameName(string a, string b) =>
        a.Equals(b, StringComparison.OrdinalIgnoreCase);

    private static bool AreSameId(Guid a, Guid b) =>
        a == b;

    private bool ClassExistsByName(string name) =>
        Exists(c => AreSameName(c.Name, name));

    private bool ClassExistsById(Guid id) =>
        Exists(c => c.Id == id);

    private bool NamespaceExistsByName(string name) =>
        namespaceEntityRepository.Exists(n => AreSameName(n.Name, name));

    private static bool IsPredefinedClassId(Guid id) =>
        AreSameId(id, PredefinedClassEntities.Delegate.Id) ||
        AreSameId(id, PredefinedClassEntities.Object.Id) ||
        AreSameId(id, PredefinedClassEntities.String.Id) ||
        AreSameId(id, PredefinedClassEntities.Dynamic.Id) ||
        AreSameId(id, PredefinedClassEntities.Type.Id);

    private bool IsValidBaseClass(string baseClassName) =>
        baseClassName != PredefinedClassEntities.Type.Name &&
        ClassExistsByName(baseClassName);

    private static bool IsSealed(ClassEntity classEntity) =>
        classEntity.Inheritance == ClassInheritanceType.Sealed;

    private static bool IsAbstract(CreateClassEntityArgs args) =>
        args.Inheritance == ClassInheritanceType.Abstract;

    private static bool IsConcrete(ClassEntity classEntity) =>
        classEntity.Inheritance == ClassInheritanceType.Concrete;

    private static bool IsObject(ClassEntity classEntity) =>
        classEntity.Id == PredefinedClassEntities.Object.Id;

    private bool IsInheritedByOtherClass(Guid classId) =>
        GetInheritingClass(classId) is not null;

    private ClassEntity? GetInheritingClass(Guid classId) =>
        classEntityRepository
            .GetAll()
            .FirstOrDefault(c => c.BaseClass is not null &&
                                 AreSameId(c.BaseClass.Id, classId));
    private bool Exists(Func<ClassEntity, bool> predicate) =>
        classEntityRepository.Exists(predicate);
}
