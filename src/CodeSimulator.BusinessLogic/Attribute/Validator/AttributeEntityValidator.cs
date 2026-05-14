using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;

namespace CodeSimulator.BusinessLogic.Attribute.Validator;

public sealed class AttributeEntityValidator(
    IAttributeEntityRepository attributeEntityRepository,
    IClassEntityRepository classEntityRepository)
    : IAttributeEntityValidator
{
    public void CreateValidator(CreateAttributeEntityArgs args, string classEntityId)
    {
        var parsedId = Guid.Parse(classEntityId);

        EnsureClassExists(parsedId);
        EnsureClassIsNotPredefined(parsedId);

        var classEntity = classEntityRepository.GetById(parsedId);
        EnsureInstanceIsSubClassOfReference(args);
        EnsureAttributeNameIsUniqueInClass(args.Name, classEntity.Id);
        EnsureStaticDoesNotHideInstanceAttribute(args.Name, classEntity.Name, args.Scope);
    }

    public void UpdateValidator(CreateAttributeEntityArgs args, string attributeId)
    {
        EnsureAttributeExists(attributeId);

        var attributeToUpdate = attributeEntityRepository.GetAttributeByIdWithDataType(Guid.Parse(attributeId));

        EnsureInstanceIsSubClassOfReference(args);
        EnsureAttributeNameIsUniqueInClass(args.Name, attributeToUpdate.ClassAssociatedId, attributeToUpdate.Id);
        EnsureStaticDoesNotHideInstanceAttribute(args.Name, attributeToUpdate.ClassAssociated.Name, args.Scope);
    }

    public void DeleteValidator(string attributeId)
    {
        EnsureAttributeExists(attributeId);
    }

    private void EnsureAttributeNameIsUniqueInClass(string name, Guid classId, Guid? excludeId = null)
    {
        var isDuplicated = Exists(a =>
            a.ClassAssociatedId == classId &&
            a.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
            (!excludeId.HasValue || a.Id != excludeId.Value));

        if(isDuplicated)
        {
            throw new EntityAlreadyExistsException($"Attribute with name '{name}' already exists in this class.");
        }
    }

    private bool Exists(Func<AttributeEntity, bool> predicate)
    {
        return attributeEntityRepository.Exists(predicate);
    }

    private void EnsureClassExists(Guid classId)
    {
        var exists = classEntityRepository.Exists(c => c.Id == classId);

        if(!exists)
        {
            throw new EntityNotFoundException($"Class does not exist.");
        }
    }

    private void EnsureAttributeExists(string attributeId)
    {
        var exists = Exists(a => a.Id.ToString().Equals(attributeId, StringComparison.OrdinalIgnoreCase));

        if(!exists)
        {
            throw new EntityNotFoundException($"Attribute with ID '{attributeId}' does not exist.");
        }
    }

    private static void EnsureClassIsNotPredefined(Guid classId)
    {
        var isPredefined = classId == PredefinedClassEntities.Object.Id ||
                           classId == PredefinedClassEntities.String.Id ||
                           classId == PredefinedClassEntities.Delegate.Id ||
                           classId == PredefinedClassEntities.Dynamic.Id
                           || classId == PredefinedClassEntities.Type.Id;
        if(isPredefined)
        {
            throw new InvalidOperationException($"Cannot add attribute to a predefined class.");
        }
    }

    private void EnsureStaticDoesNotHideInstanceAttribute(string attributeName, string className, MemberScope scope)
    {
        if(scope != MemberScope.Static)
        {
            return;
        }

        var allClasses = classEntityRepository.GetAllClassesWithAllAttributes();
        var current = classEntityRepository.GetClassByName(className);

        while(!IsObjectClass(current))
        {
            var baseClass = FindBaseClass(current, allClasses);
            if(baseClass == null)
            {
                break;
            }

            var conflict = baseClass.Attributes.Any(a =>
                a.Name.Equals(attributeName, StringComparison.OrdinalIgnoreCase) &&
                a.Scope == MemberScope.Instance);

            if(conflict)
            {
                throw new InvalidOperationException(
                    $"Cannot define a static attribute '{attributeName}' in '{current.Name}' that hides an instance attribute in '{baseClass.Name}'.");
            }

            current = baseClass;
        }
    }

    private void EnsureInstanceIsSubClassOfReference(CreateAttributeEntityArgs args)
    {
        if(IsPredefinedPrimitiveType(args.DataTypeName))
        {
            if(IsPredefinedPrimitiveType(args.InstantiatedTypeName))
            {
                return;
            }

            throw new InvalidOperationException(
                $"Cannot instantiate type '{args.InstantiatedTypeName}' for attribute '{args.Name}' of type '{args.DataTypeName}'. " +
                "Primitive types cannot be instantiated.");
        }

        var referenceType = classEntityRepository.GetClassByName(args.DataTypeName);
        var instanceType = classEntityRepository.GetClassByName(args.InstantiatedTypeName);

        if(referenceType.Id != instanceType.Id && !InheritsFrom(instanceType, referenceType))
        {
            throw new InvalidOperationException(
                $"Instance of class '{instanceType.Name}' is not a subclass of reference '{referenceType.Name}'.");
        }
    }

    private static bool InheritsFrom(ClassEntity child, ClassEntity possibleAncestor)
    {
        var current = child.BaseClass;
        while(current != null)
        {
            if(current.Id == possibleAncestor.Id)
            {
                return true;
            }

            current = current.BaseClass;
        }

        return false;
    }

    private static bool IsObjectClass(ClassEntity c) =>
        c.BaseClassId == PredefinedClassEntities.Object.Id;

    private static ClassEntity? FindBaseClass(
        ClassEntity current,
        IEnumerable<ClassEntity> allClasses) =>
        allClasses.FirstOrDefault(x => x.Id == current.BaseClassId);

    private static bool IsPredefinedPrimitiveType(string name) =>
        name.Equals("int", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("byte", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("bool", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("double", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("float", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("string", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("nuint", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("long", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("ulong", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("short", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("ushort", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("void", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("nint", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("uint", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("sbyte", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("decimal", StringComparison.OrdinalIgnoreCase);
}
