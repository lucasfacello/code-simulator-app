using CodeSimulator.BusinessLogic.Parameter;
using CodeSimulator.WebApi.Controllers.Parameter.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Parameter;

[ApiController]
[Route("methods")]
public sealed class ParameterEntityController(
    IParameterEntityLogic parameterEntityLogic)
    : ControllerBase
{
    [HttpPost("{methodSignatureEntityId}/parameters")]
    public IActionResult AddParameter([FromRoute] string methodSignatureEntityId,
        [FromBody] CreateParameterEntityRequestDto entityRequest)
    {
        var args = entityRequest.Args();
        var parameterCreated = parameterEntityLogic.Create(args, methodSignatureEntityId);

        return StatusCode(201, new CreateParameterEntityResponseDto(parameterCreated));
    }
}
