namespace CodeSimulator.BusinessLogic.Namespace.Entities;

public sealed record CreateNamespaceEntityArgs
{
    public string Name { get; }
    public string BaseNamespaceName { get; }

    public CreateNamespaceEntityArgs(string name, string? baseNamespaceName)
    {
        ValidateName(name);
        Name = name;
        BaseNamespaceName = string.IsNullOrEmpty(baseNamespaceName)
            ? PredefinedNamespaceEntities.System.Name
            : baseNamespaceName;
    }

    private static void ValidateName(string name)
    {
        if(string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "Name must not be null or empty.");
        }

        const int maxLength = 50;
        if(name.Length > maxLength)
        {
            throw new ArgumentException("Name must not be longer than 50 characters.");
        }
    }
}
