using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.LocalVariable.Validator;

public sealed class LocalVariableEntityValidator(IClassEntityRepository classEntityRepository)
    : ILocalVariableEntityValidator
{
    public void CreateLocalVariableValidations(CreateLocalVariableEntityArgs args, MethodImplementationEntity methodImplementation)
    {
        EnsureNoLocalVariableWithSameName(args.Name, methodImplementation);
        EnsureAbstractMethodDoesNotHaveBody(methodImplementation);
        EnsureInstanceIsSubClassOfReference(args.DataTypeName, args.InstantiatedTypeName);
    }

    private static void EnsureNoLocalVariableWithSameName(string name, MethodImplementationEntity methodImplementation)
    {
        var nameAlreadyUsed = methodImplementation.LocalVariables.Any(v =>
            v.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if(nameAlreadyUsed)
        {
            throw new InvalidOperationException(
                $"Local Variable with name '{name}' already exists in method '{methodImplementation.MethodSignature.Name}'.");
        }
    }

    private static void EnsureAbstractMethodDoesNotHaveBody(MethodImplementationEntity methodImplementation)
    {
        if(methodImplementation.InheritanceType == MethodInheritanceType.Abstract)
        {
            throw new InvalidOperationException(
                $"Cannot add local variable to abstract method '{methodImplementation.MethodSignature.Name}'. Abstract methods cannot have a body.");
        }
    }

    private void EnsureInstanceIsSubClassOfReference(string referenceTypeName, string instanceTypeName)
    {
        if(IsPredefinedPrimitiveType(referenceTypeName))
        {
            if(IsPredefinedPrimitiveType(instanceTypeName))
            {
                return;
            }

            throw new InvalidOperationException(
                $"Cannot instantiate type '{instanceTypeName}' for attribute of type '{referenceTypeName}'. " +
                "Primitive types cannot be instantiated.");
        }

        var referenceType = classEntityRepository.GetClassByName(referenceTypeName);
        var instanceType = classEntityRepository.GetClassByName(instanceTypeName);

        if(referenceType.Id != instanceType.Id && !InheritsFrom(instanceType, referenceType))
        {
            throw new InvalidOperationException(
                $"Instance of class '{instanceType.Name}' is not a subclass of reference '{referenceType.Name}'.");
        }
    }

    private bool InheritsFrom(ClassEntity child, ClassEntity possibleAncestor)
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
