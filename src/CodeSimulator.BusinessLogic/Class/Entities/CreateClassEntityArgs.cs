using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Namespace.Entities;

namespace CodeSimulator.BusinessLogic.Class.Entities;

public sealed record CreateClassEntityArgs
{
    public string Name { get; }
    public ClassInheritanceType Inheritance { get; }
    public string BaseClassName { get; }
    public string BaseNamespaceName { get; }

    public CreateClassEntityArgs(string name, string inheritance, string? baseClassName,
        string? baseNamespaceName)
    {
        Name = ValidateName(name);
        Inheritance = ParseInheritance(inheritance);
        BaseClassName = string.IsNullOrEmpty(baseClassName)
            ? PredefinedClassEntities.Object.Name
            : baseClassName;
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
            throw new ArgumentException("Name must not contain blank spaces in between.", nameof(name));
        }

        if(!char.IsUpper(name[0]))
        {
            throw new ArgumentException("Name must start with an uppercase letter.", nameof(name));
        }

        const int maxLength = 50;
        if(name.Length > maxLength)
        {
            throw new ArgumentException("Name must not be longer than 50 characters.", nameof(name));
        }

        var specialChars = new[] { '!', '@', '#', '$', '%', '&', '*', '.' };
        if(name.Any(c => specialChars.Contains(c)))
        {
            throw new ArgumentException("Name must not contain special characters (!@#$%&*.).", nameof(name));
        }

        var reservedWords = new[]
        {
            "class", "interface", "enum", "void", "public", "private", "protected",
            "static", "return", "new", "string", "int", "bool", "system", "attribute",
            "property", "field", "method", "select", "from", "where", "insert", "update", "delete"
        };
        if(reservedWords.Contains(name.ToLower()))
        {
            throw new ArgumentException($"Name '{name}' is a reserved word and cannot be used.", nameof(name));
        }

        return name;
    }

    private static ClassInheritanceType ParseInheritance(string inheritance)
    {
        if(!Enum.TryParse<ClassInheritanceType>(inheritance, true, out var parsed) ||
            !Enum.IsDefined(typeof(ClassInheritanceType), parsed))
        {
            throw new ArgumentOutOfRangeException(nameof(inheritance), "Inheritance must be 'Concrete', 'Abstract', or 'Sealed'.");
        }

        return parsed;
    }
}
