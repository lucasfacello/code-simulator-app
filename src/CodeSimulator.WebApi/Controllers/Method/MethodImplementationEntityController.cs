using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.WebApi.Controllers.Method.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Method;

[ApiController]
[Route("methods")]

public sealed class MethodImplementationEntityController(
    IMethodImplementationEntityLogic methodImplementationEntityLogic)
    : ControllerBase
{
    [HttpPatch("{parentMethodEntityId}/associations")]
    public void AssociateMethod([FromRoute] string parentMethodEntityId,
        AssociateMethodEntityRequestDto request)
    {
        methodImplementationEntityLogic.AssociateMethod(parentMethodEntityId, request.MethodToInvokeId);
    }
}
