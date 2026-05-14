using CodeSimulator.BusinessLogic.Attribute.Entities;

namespace CodeSimulator.WebApi.Controllers.Attribute.Models;

public sealed record GetAllClassAttributesResponseDto
{
    public Guid Id { get; }
    public string Name { get; }
    public string DataTypeName { get; }
    public string Access { get; }
    public string Scope { get; }
    public GetAllClassAttributesResponseDto(AttributeEntity attributeEntity)
    {
        Id = attributeEntity.Id;
        Name = attributeEntity.Name;
        DataTypeName = attributeEntity.DataType.Name;
        Access = attributeEntity.Access.ToString();
        Scope = attributeEntity.Scope.ToString();
    }
}
