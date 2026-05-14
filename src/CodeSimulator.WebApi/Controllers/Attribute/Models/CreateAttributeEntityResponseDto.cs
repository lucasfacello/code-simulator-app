using CodeSimulator.BusinessLogic.Attribute.Entities;

namespace CodeSimulator.WebApi.Controllers.Attribute.Models;

public sealed record CreateAttributeEntityResponseDto
{
    public Guid Id { get; }

    public CreateAttributeEntityResponseDto(AttributeEntity attributeEntity)
    {
        Id = attributeEntity.Id;
    }
}
