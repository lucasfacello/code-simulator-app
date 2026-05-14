using CodeSimulator.BusinessLogic.Namespace.Entities;

namespace CodeSimulator.WebApi.Controllers.Namespaces.Models;

public sealed record GetAllNamespaceEntityResponseDto
{
    public string Name { get; }
    public string? BaseNamespaceName { get; }

    public GetAllNamespaceEntityResponseDto(NamespaceEntity namespaceEntity)
    {
        Name = namespaceEntity.Name;
        BaseNamespaceName = namespaceEntity.BaseNamespace?.Name;
    }
}
