using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using CodeSimulator.BusinessLogic.Parameter.Validator;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.Parameter;

public sealed class ParameterEntityLogic(
    IMethodSignatureEntityLogic methodSignatureEntityLogic,
    IDataTypeEntityLogic dataTypeEntityLogic,
    IParameterEntityValidator parameterEntityValidator,
    IRepository<ParameterEntity> parameterEntityRepository)
    : IParameterEntityLogic
{
    public ParameterEntity Create(CreateParameterEntityArgs args, string methodSigantureEntityId)
    {
        var methodSignatureToAssociate = methodSignatureEntityLogic.GetMethodSignatureByIdWithParameters(Guid.Parse(methodSigantureEntityId));

        var dataTypeToAssociate = dataTypeEntityLogic.GetDataTypeByName(args.DataTypeName);

        var parameter = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = args.Name,
            DataTypeId = dataTypeToAssociate.Id,
            DataType = dataTypeToAssociate,
            MethodSignatureAssociatedId = methodSignatureToAssociate.Id,
            MethodSignatureAssociated = methodSignatureToAssociate,
            InstantiatedTypeId = dataTypeToAssociate.Id,
            InstantiatedType = dataTypeToAssociate
        };

        parameterEntityValidator.CreateParameterValidations(parameter, methodSignatureToAssociate);

        parameterEntityRepository.Create(parameter);
        SaveChanges();

        return parameter;
    }

    private void SaveChanges()
    {
        parameterEntityRepository.SaveChanges();
    }
}
