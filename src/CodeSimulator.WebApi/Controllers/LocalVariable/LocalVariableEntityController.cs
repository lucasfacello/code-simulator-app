using CodeSimulator.BusinessLogic.LocalVariable;
using CodeSimulator.WebApi.Controllers.LocalVariable.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.LocalVariable;

[ApiController]
[Route("methods")]
public class LocalVariableEntityController(
    ILocalVariableEntityLogic localVariableEntityLogic)
    : ControllerBase
{
    [HttpPost("{methodImplementationEntityId}/localVariables")]
    public IActionResult AddLocalVariable([FromRoute] string methodImplementationEntityId,
        [FromBody] CreateLocalVariableEntityRequestDto entityRequest)
    {
        var args = entityRequest.Args();
        var localVariableCreated = localVariableEntityLogic.Create(args, methodImplementationEntityId);

        return StatusCode(201, new CreateLocalVariableEntityResponseDto(localVariableCreated));
    }
}
