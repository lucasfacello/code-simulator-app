using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.WebApi.Controllers.Namespaces.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeSimulator.WebApi.Controllers.Namespaces;

[ApiController]
[Route("namespaces")]

public sealed class NamespaceEntityController(INamespaceEntityLogic namespaceEntityLogic)
    : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] CreateNamespaceEntityRequestDto request)
    {
        var args = request.Args();
        var namespaceCreatedId = namespaceEntityLogic.Create(args);

        return Created(
            $"/namespaces/{namespaceCreatedId}",
            new CreateNamespaceEntityResponseDto(namespaceCreatedId));
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var namespaces = namespaceEntityLogic.GetAll();
        var response = namespaces.Select(n =>
            new GetAllNamespaceEntityResponseDto(n)).ToList();

        return Ok(response);
    }
}
