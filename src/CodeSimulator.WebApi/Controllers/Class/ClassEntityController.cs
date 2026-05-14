using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.WebApi.Controllers.Class.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Class;

[ApiController]
[Route("classes")]
public sealed class ClassEntityController(
    IClassEntityLogic classEntityLogic)
    : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] CreateClassEntityRequestDto request)
    {
        var args = request.Args();
        var classCreated = classEntityLogic.Create(args);

        return StatusCode(201, new CreateClassEntityResponseDto(classCreated));
    }

    [HttpDelete("{classEntityId}")]
    public void Delete([FromRoute] string classEntityId)
    {
        classEntityLogic.Delete(classEntityId);
    }

    [HttpGet]
    public List<GetClassEntityResponseDto> GetAllClasses()
    {
        var classEntities = classEntityLogic.GetAllClassesWithBaseClassAndBaseNamespace();
        var response = classEntities.Select(e =>
            new GetClassEntityResponseDto(e)).ToList();

        return response;
    }

    [HttpGet("{classEntityId}")]
    public GetClassEntityResponseDto GetClassById([FromRoute] string classEntityId)
    {
        var result = new GetClassEntityResponseDto(
            classEntityLogic.GetClassByIdWithBaseClassAndBaseNamespace(classEntityId));

        return result;
    }

    [HttpPatch("{classEntityId}")]
    public void Update([FromRoute] string classEntityId,
        [FromBody] CreateClassEntityRequestDto request)
    {
        var args = request.Args();
        classEntityLogic.Update(args, classEntityId);
    }

    [HttpPatch("{classEntityId}/interfaces")]
    public void InheritInterface([FromRoute] string classEntityId,
        [FromBody] InheritInterfaceRequestDto request)
    {
        var args = request.Args();
        classEntityLogic.InheritInterface(classEntityId, args);
    }
}
