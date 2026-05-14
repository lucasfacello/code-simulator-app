using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.LocalVariable.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.LocalVariable;

public sealed class LocalVariableEntityLogic(
    IMethodImplementationEntityLogic methodImplementationEntityLogic,
    IDataTypeEntityLogic dataTypeEntityLogic,
    ILocalVariableEntityValidator localVariableEntityValidator,
    IRepository<LocalVariableEntity> localVariableEntityRepository)
    : ILocalVariableEntityLogic
{
    public LocalVariableEntity Create(CreateLocalVariableEntityArgs args, string methodEntityId)
    {
        var methodToAssociate = methodImplementationEntityLogic.GetMethodById(methodEntityId);

        localVariableEntityValidator.CreateLocalVariableValidations(args, methodToAssociate);

        var dataTypeToAssociate = dataTypeEntityLogic.GetDataTypeByName(args.DataTypeName);
        var instantiatedType = dataTypeEntityLogic.GetDataTypeByName(args.InstantiatedTypeName);

        var localVariable = new LocalVariableEntity
        {
            Id = Guid.NewGuid(),
            Name = args.Name,
            DataTypeId = dataTypeToAssociate.Id,
            DataType = dataTypeToAssociate,
            MethodImplementationId = methodToAssociate.Id,
            MethodImplementationAssociated = methodToAssociate,
            InstantiatedTypeId = instantiatedType.Id,
            InstantiatedType = instantiatedType
        };

        localVariableEntityRepository.Create(localVariable);
        SaveChanges();

        return localVariable;
    }

    private void SaveChanges()
    {
        localVariableEntityRepository.SaveChanges();
    }
}
