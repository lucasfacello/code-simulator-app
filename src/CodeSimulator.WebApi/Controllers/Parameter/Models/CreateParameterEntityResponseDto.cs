using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.WebApi.Controllers.Parameter.Models;

public sealed record CreateParameterEntityResponseDto
{
    public Guid Id { get; }

    public CreateParameterEntityResponseDto(ParameterEntity localVariableEntity)
    {
        Id = localVariableEntity.Id;
    }
}
