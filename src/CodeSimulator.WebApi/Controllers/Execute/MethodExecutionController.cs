using CodeSimulator.BusinessLogic.MethodExecution;
using CodeSimulator.WebApi.Controllers.Execute.Models;
using CodeSimulator.WebApi.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Execute;

[ApiController]
[Route("methods")]
public sealed class MethodExecutionController(
    IMethodExecutionLogic methodExecutionLogic)
    : ControllerBase
{
    [HttpPost("executions")]
    [TypeFilter(typeof(AuthorizationFilter))]
    public IActionResult ExecuteMethod([FromBody] ExecuteMethodEntityRequestDto request)
    {
        var args = request.Args();
        var result = methodExecutionLogic.Execute(args);

        return Content(result.TransformationResult, result.ContentType);
    }

    [HttpGet("transformers")]
    public List<AvailablePluginsDto> GetAvailablePlugins()
    {
        var transformers = methodExecutionLogic.GetAvailablePlugins()
            .Select(plugin => new AvailablePluginsDto(plugin))
            .ToList();

        return transformers;
    }
}
