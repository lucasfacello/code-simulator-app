namespace CodeSimulator.BusinessLogic.MethodExecution.Entities;

public sealed class ExecuteParameterInstance
{
    public string ParameterId { get; init; } = null!;
    public string InstantiatedTypeName { get; init; } = null!;
}
