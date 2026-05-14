using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.WebApi.Controllers.Attribute.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Attribute;

[ApiController]
[Route("classes/{classEntityId}/attributes")]
public sealed class ClassAttributesController(
    IAttributeEntityLogic attributeEntityLogic)
    : ControllerBase
{
    [HttpPost]
    public IActionResult AddAttribute([FromRoute] string classEntityId,
        [FromBody] CreateAttributeEntityRequestDto entityRequest)
    {
        var args = entityRequest.Args();
        var attributeCreated = attributeEntityLogic.Create(args, classEntityId);

        return StatusCode(201, new CreateAttributeEntityResponseDto(attributeCreated));
    }

    [HttpGet]
    public List<GetAllClassAttributesResponseDto> GetAllAttributes([FromRoute] string classEntityId)
    {
        var attributes = attributeEntityLogic.GetAllAttributes(classEntityId);
        var response = attributes.Select(a =>
            new GetAllClassAttributesResponseDto(a)).ToList();

        return response;
    }
}
