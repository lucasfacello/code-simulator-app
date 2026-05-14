namespace CodeSimulator.BusinessLogic.Class.Entities;

public sealed record InheritInterfaceArgs
{
    public string InterfaceName { get; }

    public InheritInterfaceArgs(string interfaceName)
    {
        if(string.IsNullOrEmpty(interfaceName))
        {
            throw new ArgumentNullException(nameof(interfaceName), "Interface name must not be null or empty.");
        }

        InterfaceName = interfaceName;
    }
}
