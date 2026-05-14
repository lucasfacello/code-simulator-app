using CodeSimulator.BusinessLogic.MethodExecution.Entities;

namespace CodeSimulator.WebApi.Controllers.Execute.Models;

public sealed record ExecuteMethodEntityRequestDto
{
    public required string ReferenceTypeId { get; init; }
    public required string ObjectTypeId { get; init; }
    public required string MethodId { get; init; }
    public required string? PluginName { get; init; }
    public List<ExecuteParameterInstance> ParameterInstances { get; init; } = [];

    public ExecuteMethodEntityArgs Args()
    {
        return new ExecuteMethodEntityArgs(
            ReferenceTypeId,
            ObjectTypeId,
            MethodId,
            PluginName,
            ParameterInstances);
    }
}
