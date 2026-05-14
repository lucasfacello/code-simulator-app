using CodeSimulator.BusinessLogic.Class.Entities;

namespace CodeSimulator.WebApi.Controllers.Class.Models;

public class InheritInterfaceRequestDto
{
    public required string InterfaceName { get; set; }

    public InheritInterfaceArgs Args()
    {
        return new InheritInterfaceArgs(InterfaceName);
    }
}
