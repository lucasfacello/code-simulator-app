using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.WebApi.Controllers.Interface.Models;

public sealed record ParameterDto
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string DataTypeName { get; init; }

    public ParameterDto(ParameterEntity parameterEntity)
    {
        Id = parameterEntity.Id.ToString();
        Name = parameterEntity.Name;
        DataTypeName = parameterEntity.DataType.Name;
    }
}
