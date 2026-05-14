using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.WebApi.Controllers.Method.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Method;

[ApiController]
[Route("classes/{classEntityId}/methods")]
public class ClassMethodImplementationsController(
    IMethodImplementationEntityLogic methodImplementationEntityLogic)
    : ControllerBase
{
    [HttpPost]
    public IActionResult AddMethod([FromRoute] string classEntityId,
        [FromBody] CreateMethodImplementationEntityRequestDto entityRequest)
    {
        var args = entityRequest.Args();
        var methodCreated = methodImplementationEntityLogic.Create(args, classEntityId);

        return StatusCode(201, new CreateMethodImplementationEntityResponseDto(methodCreated));
    }

    [HttpGet]
    public List<GetAllClassMethodsResponseDto> GetAllMethods([FromRoute] string classEntityId)
    {
        var methods = methodImplementationEntityLogic.GetAllMethods(classEntityId);
        var response = methods.Select(m =>
            new GetAllClassMethodsResponseDto(m)).ToList();

        return response;
    }
}
