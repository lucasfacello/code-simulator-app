namespace CodeSimulator.BusinessLogic.Namespace.Entities;

public sealed class NamespaceEntity
    : NamespaceMemberEntity
{
    public List<NamespaceMemberEntity> Children { get; init; } = [];
}
