namespace CodeSimulator.WebApi.Controllers.Namespaces.Models;

public sealed record CreateNamespaceEntityResponseDto
{
    public Guid Id { get; }

    public CreateNamespaceEntityResponseDto(Guid namespaceEntityId)
    {
        Id = namespaceEntityId;
    }
}
