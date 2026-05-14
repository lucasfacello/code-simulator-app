using CodeSimulator.BusinessLogic.Class.Entities;

namespace CodeSimulator.WebApi.Controllers.Class.Models;

public sealed record CreateClassEntityRequestDto
{
    public required string Name { get; init; }
    public required string Inheritance { get; init; }
    public string? BaseClassName { get; init; }
    public string? BaseNamespaceName { get; init; }

    public CreateClassEntityArgs Args()
    {
        return new CreateClassEntityArgs(
            Name,
            Inheritance,
            BaseClassName,
            BaseNamespaceName);
    }
}
