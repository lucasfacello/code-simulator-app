using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.WebApi.Controllers.Parameter.Models;

public sealed record CreateParameterEntityRequestDto
{
    public required string Name { get; init; }
    public required string DataTypeName { get; init; }

    public CreateParameterEntityArgs Args()
    {
        return new CreateParameterEntityArgs(
            Name,
            DataTypeName);
    }
}
