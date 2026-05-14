using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.WebApi.Controllers.Interface.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Interface;

[ApiController]
[Route("interfaces")]
public sealed class InterfaceEntityController(
    IInterfaceEntityLogic interfaceEntityLogic)
    : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] CreateInterfaceEntityRequestDto request)
    {
        var args = request.Args();
        var interfaceCreatedId = interfaceEntityLogic.Create(args);

        return StatusCode(201, new CreateInterfaceEntityResponseDto(interfaceCreatedId));
    }

    [HttpPost("{interfaceEntityId}/methodSignatures")]
    public IActionResult AddMethodSignature([FromRoute] string interfaceEntityId,
        [FromBody] CreateMethodSignatureEntityRequestDto request)
    {
        var args = request.Args();
        var methodSignatureCreatedId = interfaceEntityLogic.AddMethodSignature(args, interfaceEntityId);

        return StatusCode(201, new CreateMethodSignatureEntityResponseDto(methodSignatureCreatedId));
    }

    [HttpDelete("{interfaceEntityId}")]
    public void Delete([FromRoute] string interfaceEntityId)
    {
        interfaceEntityLogic.Delete(interfaceEntityId);
    }

    [HttpGet]
    public List<GetInterfaceEntityResponseDto> GetAllInterfaces()
    {
        var interfaceEntities = interfaceEntityLogic.GetAll();
        var response = interfaceEntities.Select(e =>
            new GetInterfaceEntityResponseDto(e)).ToList();

        return response;
    }

    [HttpGet("{interfaceEntityId}/methodSignatures")]
    public List<GetMethodSignatureEntityResponseDto> GetAllMethodSignaturesFromInterface([FromRoute] string interfaceEntityId)
    {
        var methodSignatures = interfaceEntityLogic.GetAllMethodSignatures(interfaceEntityId);
        var response = methodSignatures
            .Select(ms => new GetMethodSignatureEntityResponseDto(ms))
            .ToList();

        return response;
    }
}
