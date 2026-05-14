namespace CodeSimulator.BusinessLogic.Enums;

public enum MethodInheritanceType
{
    /// <summary>
    /// Method has a concrete implementation and cannot be overridden.
    /// </summary>
    Regular,

    /// <summary>
    /// Method has a concrete implementation and can be overridden by subclasses.
    /// </summary>
    Virtual,

    /// <summary>
    /// Method overrides a virtual or abstract method from a base class.
    /// </summary>
    Override,

    /// <summary>
    /// Method overrides a base method and prevents further overriding.
    /// </summary>
    Sealed,

    /// <summary>
    /// Method has no implementation and must be overridden by subclasses.
    /// </summary>
    Abstract
}
