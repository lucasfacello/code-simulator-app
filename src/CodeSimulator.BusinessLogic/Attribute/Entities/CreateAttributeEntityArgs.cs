using CodeSimulator.BusinessLogic.Enums;

namespace CodeSimulator.BusinessLogic.Attribute.Entities;

public sealed record CreateAttributeEntityArgs
{
    public string Name { get; }
    public string DataTypeName { get; }
    public Accessibility Access { get; }
    public MemberScope Scope { get; }
    public string InstantiatedTypeName { get; }

    public CreateAttributeEntityArgs(string name, string datatype, string access, string scope, string? instantiatedTypeName = null)
    {
        ValidateName(name);
        ValidateDataType(datatype);

        Name = name;
        DataTypeName = datatype;
        Access = ParseAccess(access);
        Scope = ParsedScope(scope);
        InstantiatedTypeName = string.IsNullOrEmpty(instantiatedTypeName)
            ? datatype
            : instantiatedTypeName;
    }

    private static void ValidateName(string name)
    {
        if(string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "Name must not be null or empty.");
        }

        if(name.Contains(" "))
        {
            throw new ArgumentException("Name must not contain blank spaces in between.");
        }

        if(!char.IsUpper(name[0]))
        {
            throw new ArgumentException("Name must start with an uppercase letter.");
        }

        const int maxAttributeNameLength = 50;
        if(name.Length > maxAttributeNameLength)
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
            "property", "field", "method", "select", "from", "where", "insert", "update",
            "delete"
        };

        if(reservedWords.Contains(name.ToLower()))
        {
            throw new ArgumentException($"Name '{name}' is a reserved word and cannot be used.");
        }
    }

    private static void ValidateDataType(string datatype)
    {
        if(string.IsNullOrEmpty(datatype))
        {
            throw new ArgumentNullException(nameof(datatype), "DataType must not be null or empty.");
        }
    }

    private static Accessibility ParseAccess(string access)
    {
        if(!Enum.TryParse<Accessibility>(access, true, out var parsedAccess) ||
            !Enum.IsDefined(typeof(Accessibility), parsedAccess))
        {
            throw new ArgumentOutOfRangeException(nameof(access), "Access must be 'public', 'private', or 'protected'.");
        }

        return parsedAccess;
    }

    private static MemberScope ParsedScope(string scope)
    {
        if(!Enum.TryParse<MemberScope>(scope, true, out var parsedScope) ||
            !Enum.IsDefined(typeof(MemberScope), parsedScope))
        {
            throw new ArgumentOutOfRangeException(nameof(scope), "Scope must be 'instance' or 'static'.");
        }

        return parsedScope;
    }
}
