using Assembly.Abstractions;
using Assembly.Abstractions.Models;
using Assembly.Loader;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodExecution.Default;
using CodeSimulator.BusinessLogic.MethodExecution.Entities;
using CodeSimulator.BusinessLogic.MethodExecution.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.MethodExecution;

public sealed class MethodExecutionLogic(
    IClassEntityLogic classEntityLogic,
    IMethodImplementationEntityLogic methodImplementationEntityLogic,
    IMethodExecutionValidator methodExecutionValidator,
    IPluginLoader<IResponseTransformer> pluginLoader)
    : IMethodExecutionLogic
{
    public TransformResult Execute(ExecuteMethodEntityArgs args)
    {
        var classReference = classEntityLogic.GetClassByIdWithMethods(args.ReferenceTypeId);
        var classObject = classEntityLogic.GetClassByIdWithMethods(args.ObjectTypeId);
        var methodToExecute = methodImplementationEntityLogic.GetMethodById(args.MethodId);

        methodExecutionValidator.ExecuteValidations(methodToExecute, classReference, classObject);
        methodExecutionValidator.ValidateParameterInstances(methodToExecute, args.ParameterInstances);

        AssignParameterInstantiatedTypes(methodToExecute, args.ParameterInstances);

        var classWithMethodImplementation = GetClassWithMethodImplemented(classReference, classObject, methodToExecute);

        var callSequence = RecursiveChildMethodsTrace(methodToExecute, classObject);

        var result = new ExecuteResult
        {
            ClassReferenceName = classReference.Name,
            MethodName = methodToExecute.MethodSignature.Name,
            Parameters = methodToExecute.MethodSignature.Parameters
                .Select(p => new ParameterResult(p)).ToList(),
            ClassWithMethodImplementationName = classWithMethodImplementation.Name,
            Call = callSequence
        };

        var transformedResult = TransformWithContentType(result, args.PluginName);

        return transformedResult;
    }

    private void AssignParameterInstantiatedTypes(MethodImplementationEntity methodToExecute,
        List<ExecuteParameterInstance> parameterInstances)
    {
        foreach(var param in methodToExecute.MethodSignature.Parameters)
        {
            var instanceInfo = parameterInstances
                .FirstOrDefault(p => Guid.Parse(p.ParameterId) == param.Id);

            if(instanceInfo != null)
            {
                var instantiatedType = classEntityLogic.GetClassByName(instanceInfo.InstantiatedTypeName);
                param.InstantiatedType = instantiatedType;
            }
        }
    }

    private TransformResult TransformWithContentType(ExecuteResult result, string? pluginName)
    {
        var transformer = string.IsNullOrEmpty(pluginName)
            ? new PlainTextTransformer()
            : pluginLoader.GetImplementation("Name", pluginName);

        var dto = new ExecuteResultDto
        {
            ClassReferenceName = result.ClassReferenceName,
            MethodName = result.MethodName,
            Parameters = result.Parameters
                .Select(p => new ParameterResultDto
                {
                    Name = p.Name,
                    InstanceDataTypeName = p.InstanceDataTypeName
                })
                .ToList(),
            ClassWithMethodImplementationName = result.ClassWithMethodImplementationName,
            Call = result.Call
                .Select(MapCallDto)
                .ToList()
        };

        var transformationResult = new TransformResult(
            transformer.Transform(dto),
            transformer.ContentType);

        return transformationResult;
    }

    public List<IResponseTransformer> GetAvailablePlugins()
    {
        return pluginLoader
            .GetImplementations()
            .ToList();
    }

    private static CallResultDto MapCallDto(CallResult c)
        => new()
        {
            InvocationForm = c.InvocationForm,
            InvokedClassName = c.InvokedClassName,
            MethodName = c.MethodName,
            Parameters = c.Parameters
                .Select(p => new ParameterResultDto
                {
                    Name = p.Name,
                    InstanceDataTypeName = p.InstanceDataTypeName
                })
                .ToList(),
            SubCalls = c.SubCalls
                .Select(MapCallDto)
                .ToList()
        };

    private static ClassEntity GetClassWithMethodImplemented(ClassEntity classReference, ClassEntity classObject, MethodImplementationEntity methodImplementationToExecute)
    {
        var classObjectHasMethodImplementation = classObject.MethodImplementations.Any(m =>
            m.MethodSignature.Name == methodImplementationToExecute.MethodSignature.Name &&
            m.MethodSignature.Parameters.Select(p => p.DataType.Name)
                .SequenceEqual(methodImplementationToExecute.MethodSignature.Parameters.Select(p => p.DataType.Name)));

        return classObjectHasMethodImplementation ? classObject : classReference;
    }

    private List<CallResult> RecursiveChildMethodsTrace(MethodImplementationEntity methodImplementationToExecute, ClassEntity objectClass)
    {
        var result = new List<CallResult>();
        var associations = methodImplementationToExecute.ChildAssociations.OrderBy(a => a.CreatedAt).ToList();

        foreach(var association in associations)
        {
            var invocationForm = GetFormOfInvocation(association);
            var childMethodId = association.ChildMethodImplementationId;
            var method = methodImplementationEntityLogic.GetMethodById(childMethodId.ToString());
            if(invocationForm != "base")
            {
                var methodWithAllAttributes = GetMethodImplementationIfNeeded(method, objectClass);

                if(method.Id != methodWithAllAttributes.Id)
                {
                    method = methodImplementationEntityLogic.GetMethodById(methodWithAllAttributes.Id.ToString());
                }
            }

            var invocatedClass = method.ClassAssociated;

            result.Add(new CallResult
            {
                InvocationForm = invocationForm,
                InvokedClassName = invocatedClass.Name,
                MethodName = method.MethodSignature.Name,
                Parameters = method.MethodSignature.Parameters
                    .Select(p => new ParameterResult(p)).ToList(),
                SubCalls = RecursiveChildMethodsTrace(method, invocatedClass)
            });
        }

        return result;
    }

    private MethodImplementationEntity GetMethodImplementationIfNeeded(MethodImplementationEntity abstractMethodImplementation, ClassEntity objectClass)
    {
        var method = FindMethodOverrideInHierarchy(objectClass, abstractMethodImplementation);
        return method ?? abstractMethodImplementation;
    }

    private MethodImplementationEntity? FindMethodOverrideInHierarchy(ClassEntity currentClass, MethodImplementationEntity baseMethodImplementation)
    {
        var match = currentClass.MethodImplementations.FirstOrDefault(m =>
            m.MethodSignature.Name == baseMethodImplementation.MethodSignature.Name &&
            m.MethodSignature.Parameters.Select(p => p.DataType.Name)
                .SequenceEqual(baseMethodImplementation.MethodSignature.Parameters.Select(p => p.DataType.Name)) &&
            m.InheritanceType != MethodInheritanceType.Abstract);

        if(match is not null)
        {
            return match;
        }

        var subtypes = GetAllSubclasses(currentClass);
        return subtypes.Select(subclass =>
                FindMethodOverrideInHierarchy(subclass, baseMethodImplementation)).OfType<MethodImplementationEntity>()
            .FirstOrDefault();
    }

    private List<ClassEntity> GetAllSubclasses(ClassEntity baseClass)
    {
        return classEntityLogic.GetAll()
            .Where(c => c.BaseClass?.Id == baseClass.Id)
            .ToList();
    }

    private static string GetFormOfInvocation(MethodAssociationEntity assoc)
    {
        if(assoc.InvocationType == "base")
        {
            return "base";
        }

        return assoc.AttributeInvokes?.Name
               ?? assoc.ParameterInvokes?.Name
               ?? assoc.LocalVariableInvokes?.Name
               ?? "this";
    }
}
