namespace CodeSimulator.BusinessLogic.Namespace.Entities;

public static class PredefinedNamespaceEntities
{
    private static readonly Guid ObjectId = Guid.Parse("030c21ec-0921-48e3-af7e-68fda450daca");

    public static readonly NamespaceEntity System = CreatePredefined("System", ObjectId);

    private static NamespaceEntity CreatePredefined(string name, Guid id) =>
        new()
        {
            Id = id,
            Name = name,
            BaseNamespaceId = null,
            BaseNamespace = null,
            Children = []
        };

    public static object ToSeedModel(this NamespaceEntity source) => new
    {
        source.Id,
        source.Name
    };
}
