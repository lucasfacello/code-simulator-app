using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodExecution.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodExecution.Validator;

public sealed class MethodExecutionValidator(IClassEntityLogic classEntityLogic)
    : IMethodExecutionValidator
{
    public void ExecuteValidations(MethodImplementationEntity methodImplementationToExecute, ClassEntity classReference, ClassEntity classObject)
    {
        EnsureMethodExistsInEitherClass(methodImplementationToExecute, classReference, classObject);
        EnsureObjectIsNotAbstract(classObject);
        EnsureObjectIsSubClassOfReference(classReference, classObject);
    }

    public void ValidateParameterInstances(MethodImplementationEntity methodImplementation, List<ExecuteParameterInstance> parameterInstances)
    {
        foreach(var instance in parameterInstances)
        {
            var parameter = methodImplementation.MethodSignature.Parameters
                .FirstOrDefault(p => p.Id == Guid.Parse(instance.ParameterId));

            if(parameter == null)
            {
                throw new InvalidOperationException($"No parameter found with ID {instance.ParameterId}.");
            }

            var referenceType = parameter.DataType;
            var instanceType = classEntityLogic.GetClassByName(instance.InstantiatedTypeName);

            if(IsPredefinedPrimitiveType(referenceType.Name))
            {
                throw new InvalidOperationException($"Cannot assign an instanced type to primitive parameter '{parameter.Name}'.");
            }

            if(referenceType.Id != instanceType.Id && !InheritsFrom(instanceType, referenceType))
            {
                throw new InvalidOperationException(
                    $"The instance type '{instanceType.Name}' is not a subclass of the parameter type '{referenceType.Name}'.");
            }
        }
    }

    private static void EnsureMethodExistsInEitherClass(MethodImplementationEntity methodImplementation, ClassEntity classRef, ClassEntity classObj)
    {
        var existsInRef = classRef.MethodImplementations.Any(m => m.Id == methodImplementation.Id);
        var existsInObj = classObj.MethodImplementations.Any(m => m.Id == methodImplementation.Id);

        if(!existsInRef && !existsInObj)
        {
            throw new InvalidOperationException($"Method '{methodImplementation.MethodSignature.Name}' does not exist in class '{classRef.Name}' or object '{classObj.Name}'.");
        }
    }

    private static void EnsureObjectIsNotAbstract(ClassEntity classObj)
    {
        if(classObj.Inheritance == ClassInheritanceType.Abstract)
        {
            throw new InvalidOperationException($"Cannot execute method on abstract class '{classObj.Name}'.");
        }
    }

    private static void EnsureObjectIsSubClassOfReference(ClassEntity classRef, ClassEntity classObj)
    {
        if(classRef.Id != classObj.Id && !InheritsFrom(classObj, classRef))
        {
            throw new InvalidOperationException(
                $"Object of class '{classObj.Name}' is not a subclass of reference '{classRef.Name}'.");
        }
    }

    private static bool InheritsFrom(ClassEntity child, DataTypeEntity possibleAncestor)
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
