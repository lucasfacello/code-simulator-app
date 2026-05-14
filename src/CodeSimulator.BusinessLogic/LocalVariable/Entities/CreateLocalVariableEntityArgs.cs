namespace CodeSimulator.BusinessLogic.LocalVariable.Entities;

public sealed record CreateLocalVariableEntityArgs
{
    public string Name { get; }
    public string DataTypeName { get; }
    public string InstantiatedTypeName { get; }

    public CreateLocalVariableEntityArgs(string name, string dataTypeName, string? instantiatedTypeName = null)
    {
        ValidateName(name);
        ValidateTypeName(dataTypeName);

        Name = name;
        DataTypeName = dataTypeName;
        InstantiatedTypeName = string.IsNullOrEmpty(instantiatedTypeName)
            ? dataTypeName
            : instantiatedTypeName;
    }

    private static void ValidateName(string name)
    {
        if(string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "Name cannot be null or empty.");
        }

        if(name.Contains(" "))
        {
            throw new ArgumentException("Name must not contain blank spaces in between.", nameof(name));
        }

        if(!char.IsLower(name[0]))
        {
            throw new ArgumentException("Name must start with a lowercase letter.", nameof(name));
        }

        if(name.Length > 50)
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
            "property", "field", "method", "select", "from", "where", "insert", "update",
            "delete"
        };
        if(reservedWords.Contains(name.ToLower()))
        {
            throw new ArgumentException($"Name '{name}' is a reserved word and cannot be used.", nameof(name));
        }
    }

    private static void ValidateTypeName(string typeName)
    {
        if(string.IsNullOrEmpty(typeName))
        {
            throw new ArgumentNullException(nameof(typeName), "TypeName cannot be null or empty.");
        }
    }
}
