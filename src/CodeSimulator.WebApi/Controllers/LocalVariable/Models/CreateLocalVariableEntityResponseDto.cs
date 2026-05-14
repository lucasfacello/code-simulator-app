using CodeSimulator.BusinessLogic.LocalVariable.Entities;

namespace CodeSimulator.WebApi.Controllers.LocalVariable.Models;

public sealed record CreateLocalVariableEntityResponseDto
{
    public Guid Id { get; }

    public CreateLocalVariableEntityResponseDto(LocalVariableEntity localVariableEntity)
    {
        Id = localVariableEntity.Id;
    }
}
