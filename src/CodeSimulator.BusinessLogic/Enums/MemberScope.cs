namespace CodeSimulator.BusinessLogic.Enums;

public enum MemberScope
{
    /// <summary>
    /// Represents members that are tied to an instance of the class.
    /// Each object of the class has its own copy.
    /// </summary>
    Instance,

    /// <summary>
    /// Represents members that are tied to the class itself rather than to any object.
    /// Shared across all instances.
    /// </summary>
    Static
}
