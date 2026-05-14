using CodeSimulator.BusinessLogic.Enums;

namespace CodeSimulator.BusinessLogic.MethodImplementation.Entities;

public sealed record CreateMethodImplementationEntityArgs
{
    public string Name { get; }
    public MethodInheritanceType InheritanceType { get; }
    public string ReturnTypeName { get; }
    public Accessibility Access { get; }
    public MemberScope Scope { get; }

    public CreateMethodImplementationEntityArgs(string name, string inheritanceType, string returnTypeName, string access, string scope)
    {
        InheritanceType = ParseMethodInheritanceType(inheritanceType);
        Access = ParseAccessibility(access);
        Scope = ParseMemberScope(scope);

        Name = name;
        ReturnTypeName = returnTypeName;
    }

    private static MethodInheritanceType ParseMethodInheritanceType(string inheritanceType)
    {
        if(!Enum.TryParse<MethodInheritanceType>(inheritanceType, true, out var parsedType) ||
            !Enum.IsDefined(typeof(MethodInheritanceType), parsedType))
        {
            throw new ArgumentOutOfRangeException(nameof(inheritanceType), "Inheritance type must be 'Regular', 'Virtual', 'Override', 'Sealed', or 'Abstract'.");
        }

        return parsedType;
    }

    private static Accessibility ParseAccessibility(string accessibility)
    {
        if(!Enum.TryParse<Accessibility>(accessibility, true, out var parsedAccess) ||
            !Enum.IsDefined(typeof(Accessibility), parsedAccess))
        {
            throw new ArgumentOutOfRangeException(nameof(accessibility), "Access must be 'Public', 'Private', or 'Protected'.");
        }

        return parsedAccess;
    }

    private static MemberScope ParseMemberScope(string scope)
    {
        if(!Enum.TryParse<MemberScope>(scope, true, out var parsedScope) ||
            !Enum.IsDefined(typeof(MemberScope), parsedScope))
        {
            throw new ArgumentOutOfRangeException(nameof(scope), "Scope must be 'Static' or 'Instance'.");
        }

        return parsedScope;
    }
}
