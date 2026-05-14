using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.WebApi.Controllers.Attribute.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Attribute;

[ApiController]
[Route("attributes/{attributeId}")]
public sealed class AttributeEntityController(
    IAttributeEntityLogic attributeEntityLogic)
    : ControllerBase
{
    [HttpGet]
    public GetAllClassAttributesResponseDto GetAttributeById([FromRoute] string attributeId)
    {
        var attributeEntity = attributeEntityLogic.GetById(attributeId);
        var result = new GetAllClassAttributesResponseDto(attributeEntity);

        return result;
    }

    [HttpPatch]
    public void UpdateAttribute([FromBody] CreateAttributeEntityRequestDto request,
        [FromRoute] string attributeId)
    {
        var args = request.Args();

        attributeEntityLogic.Update(args, attributeId);
    }

    [HttpDelete]
    public void DeleteAttribute([FromRoute] string attributeId)
    {
        attributeEntityLogic.Delete(attributeId);
    }
}
