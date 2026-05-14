using CodeSimulator.BusinessLogic.Namespace.Entities;

namespace CodeSimulator.BusinessLogic.Interface.Entities;

public sealed record CreateInterfaceEntityArgs
{
    public string Name { get; }
    public string BaseNamespaceName { get; }
    public CreateInterfaceEntityArgs(string name, string? baseNamespaceName)
    {
        Name = ValidateName(name);
        BaseNamespaceName = string.IsNullOrEmpty(baseNamespaceName)
            ? PredefinedNamespaceEntities.System.Name
            : baseNamespaceName;
    }

    private static string ValidateName(string name)
    {
        if(string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "Name must not be null or empty.");
        }

        if(name.Contains(" "))
        {
            throw new ArgumentException("Name must not contain blank spaces in between.");
        }

        if(!name.StartsWith('I'))
        {
            throw new ArgumentException("Name must start with an I letter.");
        }

        const int maxLength = 50;
        if(name.Length > maxLength)
        {
            throw new ArgumentException("Name must not be longer than 50 characters.");
        }

        var specialChars = new[] { '!', '@', '#', '$', '%', '&', '*', '.' };
        if(name.Any(c => specialChars.Contains(c)))
        {
            throw new ArgumentException("Name must not contain special characters (!@#$%&*.).");
        }

        var reservedWords = new[]
        {
            "class", "interface", "enum", "void", "public", "private", "protected",
            "static", "return", "new", "string", "int", "bool", "system", "attribute",
            "property", "field", "method", "select", "from", "where", "insert", "update", "delete"
        };
        if(reservedWords.Contains(name.ToLower()))
        {
            throw new ArgumentException($"Name '{name}' is a reserved word and cannot be used.");
        }

        return name;
    }
}
