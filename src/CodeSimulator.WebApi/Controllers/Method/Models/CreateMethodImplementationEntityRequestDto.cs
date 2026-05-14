using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.WebApi.Controllers.Method.Models;

public sealed record CreateMethodImplementationEntityRequestDto
{
    public required string Name { get; init; }
    public required string InheritanceType { get; init; }
    public required string ReturnTypeName { get; init; }
    public required string Access { get; init; }
    public required string Scope { get; init; }
    public CreateMethodImplementationEntityArgs Args()
    {
        return new CreateMethodImplementationEntityArgs(
            Name,
            InheritanceType,
            ReturnTypeName,
            Access,
            Scope);
    }
}
