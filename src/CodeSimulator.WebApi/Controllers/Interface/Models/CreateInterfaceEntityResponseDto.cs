namespace CodeSimulator.WebApi.Controllers.Interface.Models;

public sealed record CreateInterfaceEntityResponseDto
{
    public Guid InterfaceEntityId { get; }

    public CreateInterfaceEntityResponseDto(Guid interfaceEntityId)
    {
        InterfaceEntityId = interfaceEntityId;
    }
}
