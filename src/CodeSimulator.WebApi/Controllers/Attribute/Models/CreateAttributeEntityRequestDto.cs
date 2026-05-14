using CodeSimulator.BusinessLogic.Attribute.Entities;

namespace CodeSimulator.WebApi.Controllers.Attribute.Models;

public sealed record CreateAttributeEntityRequestDto
{
    public required string Name { get; init; }
    public required string DataTypeName { get; init; }
    public required string Access { get; init; }
    public required string Scope { get; init; }
    public string? InstanceDataTypeName { get; init; }

    public CreateAttributeEntityArgs Args()
    {
        return new CreateAttributeEntityArgs(
            Name,
            DataTypeName,
            Access,
            Scope,
            InstanceDataTypeName);
    }
}
