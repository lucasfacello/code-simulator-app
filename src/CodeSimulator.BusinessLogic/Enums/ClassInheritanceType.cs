namespace CodeSimulator.BusinessLogic.Enums;

/// <summary>
/// Specifies the type of inheritance for a class.
/// </summary>
public enum ClassInheritanceType
{
    /// <summary>
    /// Can be instantiated and inherited.
    /// </summary>
    Concrete,

    /// <summary>
    /// Cannot be instantiated, only inherited.
    /// </summary>
    Abstract,

    /// <summary>
    /// Can be instantiated, but not inherited.
    /// </summary>
    Sealed,
}
