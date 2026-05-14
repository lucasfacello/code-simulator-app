using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.ValidatorFactory;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.Validator;

public sealed class MethodImplementationEntityValidator(
    IMethodImplementationEntityRepository methodImplementationEntityRepository,
    IClassEntityRepository classEntityRepository,
    IMethodSignatureEntityRepository methodSignatureEntityRepository,
    MethodInheritanceValidationFactory inheritanceValidationFactory)
    : IMethodImplementationEntityValidator
{
    public void CreateMethodValidations(CreateMethodImplementationEntityArgs args, string classId)
    {
        var className = classEntityRepository.GetById(Guid.Parse(classId)).Name;

        EnsureClassExists(className);
        EnsureClassItsNotPredefined(className);
        EnsureMethodDoesNotExistInClass(args.Name, className);
        EnsureStaticDoesNotHideInstanceMethod(args.Name, className, args.Scope);

        ClassEntity classEntity = classEntityRepository.GetClassByNameWithMethods(className);
        inheritanceValidationFactory.Validate(args, classEntity);
    }

    public void DeleteMethodValidations(string methodImplementationId)
    {
        EnsureMethodExists(methodImplementationId);
        EnsureMethodIsNotAssociated(methodImplementationId);
        EnsureMethodIsNotImplementingInheritedInterfaceMethod(methodImplementationId);
    }

    public void AssociateMethodsValidator(MethodImplementationEntity parentMethodImplementation, MethodImplementationEntity childMethodImplementation)
    {
        EnsureStaticDoesNotInvokeInstanceMember(parentMethodImplementation, childMethodImplementation);
        EnsureMethodIsNotAbstract(parentMethodImplementation);
        EnsureMethodDoesNotInvokeItself(parentMethodImplementation, childMethodImplementation);
        EnsureChildMethodIsReachableFromParent(parentMethodImplementation, childMethodImplementation);
        EnsureChildIsNotPrivateOutsideClass(parentMethodImplementation, childMethodImplementation);
        EnsureProtectedMethodIsAccessible(parentMethodImplementation, childMethodImplementation);
        EnsureAssociationDoesNotCreateCycle(parentMethodImplementation, childMethodImplementation);
        EnsureAbstractMethodIsImplementedBeforeBeingInvoked(childMethodImplementation);
    }

    public void ValidateFormOfInvokation(MethodAssociationEntity association)
    {
        EnsureStaticDoesNotUseThisOrBase(association);
        EnsureStaticDoesNotUseInstanceAttribute(association);
    }

    public void CreateParameterValidations(ParameterEntity parameter, Guid methodImplementationId)
    {
        EnsureMethodExists(methodImplementationId.ToString());

        var methodImplementation = methodImplementationEntityRepository.GetMethodById(methodImplementationId);

        EnsureNoSealedOverrideBySignature(parameter, methodImplementation);
        EnsureOverrideMethodStillMatchesBase(methodImplementation);
    }

    private void EnsureNoSealedOverrideBySignature(ParameterEntity newParameter, MethodImplementationEntity methodImplementation)
    {
        var simulatedSignature = BuildSignatureWithNewParameter(methodImplementation, newParameter);
        var baseClass = methodImplementation.ClassAssociated;

        var allClasses = classEntityRepository.GetAllClassesWithAllMethodsAndParameters();

        while(!IsObjectClass(baseClass))
        {
            baseClass = FindBaseClass(baseClass, allClasses);
            if(baseClass is null)
            {
                break;
            }

            if(OverridesSealedMethodBySignature(baseClass, methodImplementation.MethodSignature.Name, simulatedSignature))
            {
                throw new BusinessLogicException(
                    $"Cannot override sealed method '{methodImplementation.MethodSignature.Name}' from class '{baseClass.Name}' by matching signature.");
            }
        }
    }

    private void EnsureOverrideMethodStillMatchesBase(MethodImplementationEntity methodImplementation)
    {
        if(methodImplementation.InheritanceType != MethodInheritanceType.Override)
        {
            return;
        }

        var simulatedSignature = GetSignature(methodImplementation);

        var baseClass = methodImplementation.ClassAssociated.BaseClass;
        var allClasses = classEntityRepository.GetAllClassesWithAllMethodsAndParameters();

        while(baseClass != null)
        {
            var baseMethod = FindOverridableBaseMethod(methodImplementation.MethodSignature.Name, baseClass);

            if(baseMethod != null)
            {
                var baseSignature = GetSignature(baseMethod);

                if(!baseSignature.SequenceEqual(simulatedSignature, StringComparer.OrdinalIgnoreCase))
                {
                    throw new BusinessLogicException(
                        $"Override method '{methodImplementation.MethodSignature.Name}' does not match the signature of the base method in class '{baseClass.Name}'.");
                }

                return;
            }

            baseClass = FindBaseClass(baseClass, allClasses);
        }

        throw new BusinessLogicException(
            $"Override method '{methodImplementation.MethodSignature.Name}' has no corresponding base method to override.");
    }

    public bool InheritsFrom(ClassEntity child, ClassEntity possibleAncestor)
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

    private void EnsureMethodIsNotImplementingInheritedInterfaceMethod(string methodImplementationId)
    {
        var methodImplementation =
            methodImplementationEntityRepository.GetMethodById(Guid.Parse(methodImplementationId));

        var methodSignature =
            methodSignatureEntityRepository.GetByIdWithParameters(methodImplementation.MethodSignatureId);

        var classAssociated =
            classEntityRepository.GetClassByIdWithInheritedInterfacesAndSignatures(methodImplementation.ClassAssociatedId);

        foreach(var interfaceEntity in classAssociated.InheritedInterfaces)
        {
            foreach(var interfaceMethod in interfaceEntity.MethodSignatures.Where(interfaceMethod =>
                         MatchesSignature(methodSignature, interfaceMethod)))
            {
                throw new BusinessLogicException(
                    $"Cannot delete method '{methodSignature.Name}' because it implements " +
                    $"interface method '{interfaceMethod.Name}' from interface '{interfaceEntity.Name}'.");
            }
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

    private void EnsureClassExists(string className)
    {
        if(!classEntityRepository.Exists(c => c.Name.Equals(className, StringComparison.OrdinalIgnoreCase)))
        {
            throw new EntityNotFoundException($"Class with name '{className}' was not found.");
        }
    }

    private static void EnsureClassItsNotPredefined(string className)
    {
        if(className.Equals(PredefinedClassEntities.Delegate.Name, StringComparison.OrdinalIgnoreCase) ||
            className.Equals(PredefinedClassEntities.Object.Name, StringComparison.OrdinalIgnoreCase) ||
            className.Equals(PredefinedClassEntities.Dynamic.Name, StringComparison.OrdinalIgnoreCase) ||
            className.Equals(PredefinedClassEntities.String.Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Can't add methods to a predefined class.");
        }
    }

    private void EnsureMethodDoesNotExistInClass(string methodName, string className)
    {
        var classEntity = classEntityRepository.GetClassByName(className);

        var methodImplementations = methodImplementationEntityRepository
            .GetAllMethodsWithParameters()
            .Where(m => m.ClassAssociatedId == classEntity.Id)
            .ToList();

        var exists = methodImplementations.Any(m =>
            m.MethodSignature.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase) &&
            m.MethodSignature.Parameters.Count == 0);

        if(exists)
        {
            throw new EntityAlreadyExistsException($"Method '{methodName}' already exists in class '{className}'.");
        }
    }

    private void EnsureMethodExists(string methodId)
    {
        if(methodImplementationEntityRepository.Exists(m => m.Id.ToString().Equals(methodId, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        throw new EntityNotFoundException($"Method with ID '{methodId}' was not found.");
    }

    private void EnsureMethodIsNotAssociated(string methodId)
    {
        var method = methodImplementationEntityRepository.GetMethodById(Guid.Parse(methodId));
        if(method.ParentAssociations.Count != 0 || method.ChildAssociations.Count != 0)
        {
            throw new InvalidOperationException($"Method '{method.MethodSignature.Name}' is involved in associations and cannot be deleted.");
        }
    }

    private static void EnsureMethodDoesNotInvokeItself(MethodImplementationEntity parent, MethodImplementationEntity child)
    {
        if(parent.Id == child.Id)
        {
            throw new InvalidOperationException("A method cannot invoke itself.");
        }
    }

    private static void EnsureAssociationDoesNotCreateCycle(MethodImplementationEntity parent, MethodImplementationEntity child)
    {
        if(CreatesCycle(parent, child))
        {
            throw new BusinessLogicException($"Association between method '{parent.MethodSignature.Name}' and method '{child.MethodSignature.Name}' would create a cycle.");
        }
    }

    private void EnsureChildMethodIsReachableFromParent(MethodImplementationEntity parent, MethodImplementationEntity child)
    {
        var parentClass = parent.ClassAssociated;
        var childClass = child.ClassAssociated;

        var sameClass = parentClass.Id == childClass.Id;
        var inherits = InheritsFrom(parentClass, childClass);
        var references = parent.MethodSignature.Parameters
            .Select(p => p.DataType)
            .Concat(parent.LocalVariables.Select(v => v.DataType))
            .Concat(parentClass.Attributes.Select(a => a.DataType));

        var hasReference = references.Any(dataType =>
            dataType.Id == childClass.Id ||
            (dataType is ClassEntity dataTypeClass && InheritsFrom(dataTypeClass, childClass)));

        if(!sameClass && !inherits && !hasReference)
        {
            throw new BusinessLogicException(
                $"Method '{parent.MethodSignature.Name}' has no valid reference to invoke method '{child.MethodSignature.Name}' from class '{childClass.Name}'.");
        }
    }

    private static void EnsureChildIsNotPrivateOutsideClass(MethodImplementationEntity parent, MethodImplementationEntity child)
    {
        if(child.Access == Accessibility.Private &&
            parent.ClassAssociated.Id != child.ClassAssociated.Id)
        {
            throw new InvalidOperationException($"Cannot associate method '{parent.MethodSignature.Name}' to private method '{child.MethodSignature.Name}' from another class.");
        }
    }

    private void EnsureProtectedMethodIsAccessible(MethodImplementationEntity parent, MethodImplementationEntity child)
    {
        if(child.Access != Accessibility.Protected)
        {
            return;
        }

        var parentClass = parent.ClassAssociated;
        var childClass = child.ClassAssociated;

        var allClasses = classEntityRepository.GetAll();

        var isSame = parentClass.Id == childClass.Id;
        var isDerived = IsDerivedFrom(childClass, parentClass, allClasses);
        var isBase = IsDerivedFrom(parentClass, childClass, allClasses);

        if(!isSame && !isDerived && !isBase)
        {
            throw new InvalidOperationException(
                $"Cannot associate method '{parent.MethodSignature.Name}' to protected method '{child.MethodSignature.Name}' because the classes are not related by inheritance.");
        }
    }

    private void EnsureStaticDoesNotInvokeInstanceMember(MethodImplementationEntity parent, MethodImplementationEntity child)
    {
        if(parent.Scope != MemberScope.Static)
        {
            return;
        }

        if(child.Scope == MemberScope.Instance)
        {
            throw new InvalidOperationException(
                $"Static method '{parent.MethodSignature.Name}' cannot invoke instance method '{child.MethodSignature.Name}'.");
        }
    }

    private void EnsureStaticDoesNotUseThisOrBase(MethodAssociationEntity assoc)
    {
        if(assoc.ParentMethodImplementation.Scope != MemberScope.Static)
        {
            return;
        }

        if(assoc.InvocationType is "this" or "base")
        {
            throw new InvalidOperationException(
                $"Static method '{assoc.ParentMethodImplementation.MethodSignature.Name}' cannot invoke '{assoc.ChildMethodImplementation.MethodSignature.Name}' via '{assoc.InvocationType}'.");
        }
    }

    private void EnsureStaticDoesNotUseInstanceAttribute(MethodAssociationEntity assoc)
    {
        if(assoc.ParentMethodImplementation.Scope != MemberScope.Static)
        {
            return;
        }

        if(assoc.InvocationType == "attribute")
        {
            throw new InvalidOperationException(
                $"Static method '{assoc.ParentMethodImplementation.MethodSignature.Name}' cannot invoke '{assoc.ChildMethodImplementation.MethodSignature.Name}' via instance attribute '{assoc.AttributeInvokes?.Name}'.");
        }
    }

    private void EnsureStaticDoesNotHideInstanceMethod(string methodName, string className, MemberScope scope)
    {
        if(scope != MemberScope.Static)
        {
            return;
        }

        var allClasses = classEntityRepository.GetAllClassesWithAllMethodsAndParameters();
        var current = classEntityRepository.GetClassByName(className);

        while(!IsObjectClass(current))
        {
            var baseClass = FindBaseClass(current, allClasses);
            if(baseClass == null)
            {
                break;
            }

            if(HasMethodWithScope(baseClass, methodName, MemberScope.Instance))
            {
                throw new InvalidOperationException(
                    $"Cannot define a static method '{methodName}' in class '{className}' that hides an instance method in '{baseClass.Name}'.");
            }

            current = baseClass;
        }
    }

    private static void EnsureMethodIsNotAbstract(MethodImplementationEntity parent)
    {
        if(parent.InheritanceType == MethodInheritanceType.Abstract)
        {
            throw new InvalidOperationException(
                $"Cannot associate methods to abstract method '{parent.MethodSignature.Name}', abstract methods cannot have a body.");
        }
    }

    private void EnsureAbstractMethodIsImplementedBeforeBeingInvoked(MethodImplementationEntity methodImplementation)
    {
        if(methodImplementation.InheritanceType == MethodInheritanceType.Abstract &&
            !IsAbstractMethodImplemented(methodImplementation))
        {
            throw new InvalidOperationException(
                $"Cannot invoke abstract method '{methodImplementation.MethodSignature.Name}' because it has not been implemented by any subclass.");
        }
    }

    private bool IsAbstractMethodImplemented(MethodImplementationEntity abstractMethodImplementation)
    {
        var abstractClass = abstractMethodImplementation.ClassAssociated;
        var allClasses = classEntityRepository.GetAllClassesWithAllMethodsAndParameters();

        var subclasses = GetAllSubclasses(abstractClass, allClasses);

        return subclasses.Select(subclass => subclass.MethodImplementations.
            FirstOrDefault(m => m.MethodSignature.Name.Equals(abstractMethodImplementation.MethodSignature.Name, StringComparison.OrdinalIgnoreCase) &&
                                m.InheritanceType == MethodInheritanceType.Override &&
                                MethodSignaturesMatch(m, abstractMethodImplementation))).OfType<MethodImplementationEntity>().Any();
    }

    private static bool MethodSignaturesMatch(MethodImplementationEntity a, MethodImplementationEntity b)
    {
        var sigA = a.MethodSignature.Parameters.Select(p => p.DataType.Name).OrderBy(n => n).ToList();
        var sigB = b.MethodSignature.Parameters.Select(p => p.DataType.Name).OrderBy(n => n).ToList();

        return sigA.SequenceEqual(sigB, StringComparer.OrdinalIgnoreCase);
    }

    private static List<ClassEntity> GetAllSubclasses(ClassEntity baseClass, IEnumerable<ClassEntity> allClasses)
    {
        return allClasses
            .Where(c => IsSubclassOf(c, baseClass))
            .ToList();
    }

    private static bool IsSubclassOf(ClassEntity possibleChild, ClassEntity possibleParent)
    {
        var current = possibleChild.BaseClass;
        while(current != null)
        {
            if(current.Id == possibleParent.Id)
            {
                return true;
            }

            current = current.BaseClass;
        }

        return false;
    }

    private static List<string> GetSignature(MethodImplementationEntity methodImplementation)
    {
        return methodImplementation.MethodSignature.Parameters
            .Select(p => p.DataType.Name)
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static MethodImplementationEntity? FindOverridableBaseMethod(string methodName, ClassEntity baseClass)
    {
        return baseClass.MethodImplementations.FirstOrDefault(m =>
            m.MethodSignature.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase) &&
            (m.InheritanceType == MethodInheritanceType.Virtual ||
             m.InheritanceType == MethodInheritanceType.Abstract));
    }

    private static bool CreatesCycle(MethodImplementationEntity parent, MethodImplementationEntity child)
    {
        var visited = new HashSet<Guid>();
        return HasPathTo(child, parent.Id, visited);
    }

    private static bool HasPathTo(MethodImplementationEntity current, Guid targetId, HashSet<Guid> visited)
    {
        if(current.Id == targetId)
        {
            return true;
        }

        if(!visited.Add(current.Id))
        {
            return false;
        }

        return current.ChildAssociations.Any(a => HasPathTo(a.ChildMethodImplementation, targetId, visited));
    }

    private static bool IsDerivedFrom(ClassEntity derived, ClassEntity ancestor, IEnumerable<ClassEntity> allClasses)
    {
        var current = derived;

        while(!IsObjectClass(current))
        {
            if(current.BaseClassId == ancestor.Id)
            {
                return true;
            }

            current = FindBaseClass(current, allClasses);
            if(current == null)
            {
                break;
            }
        }

        return false;
    }

    private static bool IsObjectClass(ClassEntity classEntity)
    {
        return classEntity.BaseClassId == PredefinedClassEntities.Object.Id;
    }

    private static ClassEntity? FindBaseClass(ClassEntity current, IEnumerable<ClassEntity> allClasses)
    {
        return allClasses.FirstOrDefault(c => c.Id == current.BaseClassId);
    }

    private static bool HasMethodWithScope(ClassEntity cls, string methodName, MemberScope scope) =>
        cls.MethodImplementations.Any(m =>
            m.MethodSignature.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase)
            && m.Scope == scope
            && m.MethodSignature.Parameters.Count == 0);

    private static List<string> BuildSignatureWithNewParameter(MethodImplementationEntity methodImplementation, ParameterEntity newParam)
    {
        return methodImplementation.MethodSignature.Parameters
            .Select(p => p.DataType.Name)
            .Append(newParam.DataType.Name)
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool OverridesSealedMethodBySignature(ClassEntity baseClass, string methodName, List<string> signature)
    {
        return baseClass.MethodImplementations
            .Where(m => m.MethodSignature.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase) &&
                        m.InheritanceType == MethodInheritanceType.Sealed)
            .Any(sealedMethod =>
            {
                var sealedSignature = sealedMethod.MethodSignature.Parameters
                    .Select(p => p.DataType.Name)
                    .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                return sealedSignature.SequenceEqual(signature, StringComparer.OrdinalIgnoreCase);
            });
    }
}
