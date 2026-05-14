namespace CodeSimulator.BusinessLogic.Enums;

/// <summary>
/// Defines access levels for members.
/// </summary>
public enum Accessibility
{
    /// <summary>
    /// Accessible from any class.
    /// </summary>
    Public,

    /// <summary>
    /// Accessible only within the same class.
    /// </summary>
    Private,

    /// <summary>
    /// Accessible in derived classes.
    /// </summary>
    Protected
}
