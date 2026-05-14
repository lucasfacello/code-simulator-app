namespace CodeSimulator.BusinessLogic.MethodSignature.Entities;

public sealed record CreateMethodSignatureEntityArgs
{
    public string Name { get; }
    public string ReturnTypeName { get; }

    public CreateMethodSignatureEntityArgs(string name, string returnTypeName)
    {
        ValidateName(name);
        ValidateReturnType(returnTypeName);

        Name = name;
        ReturnTypeName = returnTypeName;
    }

    private static void ValidateName(string name)
    {
        if(string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "Method name cannot be null or empty.");
        }

        if(name.Contains(" "))
        {
            throw new ArgumentException("Method name must not contain blank spaces in between.");
        }

        if(!char.IsUpper(name[0]))
        {
            throw new ArgumentException("Method name must start with an uppercase letter.");
        }

        if(name.Length > 50)
        {
            throw new ArgumentException("Method name must not be longer than 50 characters.");
        }

        var specialChars = new[] { '!', '@', '#', '$', '%', '&', '*', '.' };
        if(name.Any(c => specialChars.Contains(c)))
        {
            throw new ArgumentException("Method name must not contain special characters (!@#$%&*.).");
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
            throw new ArgumentException($"Method name '{name}' is a reserved word and cannot be used.");
        }
    }

    private static void ValidateReturnType(string returnTypeName)
    {
        if(string.IsNullOrEmpty(returnTypeName))
        {
            throw new ArgumentNullException(nameof(returnTypeName), "Return Type name cannot be null or empty.");
        }
    }
}
