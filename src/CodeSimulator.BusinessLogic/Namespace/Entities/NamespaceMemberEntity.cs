namespace CodeSimulator.BusinessLogic.Namespace.Entities;

public abstract class NamespaceMemberEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public Guid? BaseNamespaceId { get; init; }
    public NamespaceEntity? BaseNamespace { get; init; }
}
