using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.Interface.Validator;

public sealed class InterfaceEntityValidator(IInterfaceEntityRepository interfaceEntityRepository,
    IRepository<AttributeEntity> attributeEntityRepository,
    IMethodSignatureEntityRepository methodSignatureEntityRepository,
    IMethodImplementationEntityRepository methodImplementationEntityRepository,
    INamespaceEntityRepository namespaceEntityRepository)
    : IInterfaceEntityValidator
{
    public void CreateValidations(CreateInterfaceEntityArgs args)
    {
        EnsureInterfaceEntityDoesNotExist(args.Name);
        EnsureBaseNamespaceExists(args.BaseNamespaceName);
    }

    public void DeleteValidations(Guid interfaceEntityId)
    {
        EnsureInterfaceExists(interfaceEntityId);
        EnsureInterfaceIsNotBeingInherited(interfaceEntityId);

        var interfaceEntity = interfaceEntityRepository.GetInterfaceByIdWithMethodSignatures(interfaceEntityId);

        EnsureInterfaceEntityIsNotUsedAsAttributeType(interfaceEntity);
        EnsureInterfaceEntityIsNotUsedAsMethodReturn(interfaceEntity);
        EnsureInterfaceEntityIsNotUsedAsParameterType(interfaceEntity);
        EnsureInterfaceEntityIsNotUsedAsLocalVariableType(interfaceEntity);
    }

    private void EnsureInterfaceEntityDoesNotExist(string name)
    {
        if(!InterfaceExistsByName(name))
        {
            return;
        }

        throw new EntityAlreadyExistsException($"Interface with name '{name}' already exists.");
    }

    private void EnsureBaseNamespaceExists(string baseNamespaceName)
    {
        if(NamespaceExists(baseNamespaceName))
        {
            return;
        }

        throw new EntityNotFoundException($"Base namespace was not found.");
    }

    private void EnsureInterfaceEntityIsNotUsedAsLocalVariableType(InterfaceEntity interfaceEntity)
    {
        var method = methodImplementationEntityRepository
            .GetAllMethodsWithLocalVariables()
            .FirstOrDefault(m => m.LocalVariables.Any(l => l.DataTypeId == interfaceEntity.Id));

        if(method is null)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Cannot delete interface '{interfaceEntity.Name}' because it is referenced as the type of local variable in a method.");
    }

    private void EnsureInterfaceEntityIsNotUsedAsParameterType(InterfaceEntity interfaceEntity)
    {
        var methodSignature = methodSignatureEntityRepository
            .GetAllWithParameters()
            .Except(interfaceEntity.MethodSignatures)
            .FirstOrDefault(m =>
                m.Parameters.Any(p => p.DataTypeId == interfaceEntity.Id));

        if(methodSignature is null)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Cannot delete interface '{interfaceEntity.Name}' because it is referenced as the type of parameter in method '{methodSignature.Name}'.");
    }

    private void EnsureInterfaceEntityIsNotUsedAsMethodReturn(InterfaceEntity interfaceEntity)
    {
        var method = methodSignatureEntityRepository
            .GetAll()
            .Except(interfaceEntity.MethodSignatures)
            .FirstOrDefault(m => m.ReturnTypeId == interfaceEntity.Id);

        if(method is null)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Cannot delete interface '{interfaceEntity.Name}' because it is referenced as the return type of method '{method.Name}'");
    }

    private void EnsureInterfaceEntityIsNotUsedAsAttributeType(InterfaceEntity interfaceEntity)
    {
        var attribute = attributeEntityRepository
            .GetAll()
            .FirstOrDefault(a => a.DataTypeId == interfaceEntity.Id);

        if(attribute is null)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Cannot delete interface '{interfaceEntity.Name}' because it is referenced as the type of attribute '{attribute.Name}' in class '{attribute.ClassAssociated.Name}'.");
    }

    private void EnsureInterfaceIsNotBeingInherited(Guid interfaceEntityId)
    {
        var isInherited = interfaceEntityRepository
            .IsInterfaceInheritedByAnyClass(interfaceEntityId);

        if(isInherited)
        {
            throw new BusinessLogicException($"Interface with ID '{interfaceEntityId}' is being inherited by one or more classes.");
        }
    }

    public void EnsureInterfaceExists(Guid interfaceEntityId)
    {
        if(InterfaceExists(interfaceEntityId))
        {
            return;
        }

        throw new EntityNotFoundException($"Interface with id '{interfaceEntityId}' was not found.");
    }

    private static bool AreSameName(string a, string b) =>
        a.Equals(b, StringComparison.OrdinalIgnoreCase);

    private bool InterfaceExistsByName(string name) =>
        Exists(c => AreSameName(c.Name, name));

    private bool InterfaceExists(Guid id) =>
        Exists(c => c.Id == id);

    private bool Exists(Func<InterfaceEntity, bool> predicate) =>
        interfaceEntityRepository.Exists(predicate);

    private bool NamespaceExists(string namespaceName) =>
        namespaceEntityRepository.Exists(n =>
            AreSameName(n.Name, namespaceName));
}
