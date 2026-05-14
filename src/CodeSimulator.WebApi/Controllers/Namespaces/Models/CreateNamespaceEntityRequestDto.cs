using CodeSimulator.BusinessLogic.Namespace.Entities;

namespace CodeSimulator.WebApi.Controllers.Namespaces.Models;

public sealed record CreateNamespaceEntityRequestDto
{
    public required string Name { get; init; }
    public string? BaseNamespaceName { get; init; }

    public CreateNamespaceEntityArgs Args()
    {
        return new CreateNamespaceEntityArgs(
            Name,
            BaseNamespaceName);
    }
}
