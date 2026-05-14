using CodeSimulator.BusinessLogic.LocalVariable.Entities;

namespace CodeSimulator.WebApi.Controllers.LocalVariable.Models;

public sealed record CreateLocalVariableEntityRequestDto
{
    public required string Name { get; init; }
    public required string DataTypeName { get; init; }
    public string? InstanceDataTypeName { get; init; }

    public CreateLocalVariableEntityArgs Args()
    {
        return new CreateLocalVariableEntityArgs(
            Name,
            DataTypeName,
            InstanceDataTypeName);
    }
}
