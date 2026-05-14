using CodeSimulator.BusinessLogic.Interface.Entities;

namespace CodeSimulator.WebApi.Controllers.Interface.Models;

public class GetInterfaceEntityResponseDto(InterfaceEntity interfaceEntity)
{
    public string Id { get; } = interfaceEntity.Id.ToString();
    public string Name { get; } = interfaceEntity.Name;
    public string BaseNamespaceName { get; } = interfaceEntity.BaseNamespace.Name;
}
