using CodeSimulator.BusinessLogic.Interface.Entities;

namespace CodeSimulator.WebApi.Controllers.Interface.Models;

public sealed record CreateInterfaceEntityRequestDto
{
    public required string Name { get; init; }
    public string? BaseNamespaceName { get; init; }

    public CreateInterfaceEntityArgs Args()
    {
        return new CreateInterfaceEntityArgs(Name, BaseNamespaceName);
    }
}
