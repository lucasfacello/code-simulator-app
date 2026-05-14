using CodeSimulator.BusinessLogic.MethodSignature;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Method;

[ApiController]
[Route("methods")]
public class MethodSignatureEntityController(
    IMethodSignatureEntityLogic methodSignatureEntityLogic)
    : ControllerBase
{
    [HttpDelete("{methodSignatureId}")]
    public void Delete([FromRoute] string methodSignatureId)
    {
        methodSignatureEntityLogic.Delete(methodSignatureId);
    }
}
