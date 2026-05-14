namespace CodeSimulator.BusinessLogic.MethodExecution.Entities;

public sealed record CallResult
{
    public string InvocationForm { get; init; } = null!;
    public string InvokedClassName { get; init; } = null!;
    public string MethodName { get; init; } = null!;
    public List<ParameterResult> Parameters { get; init; } = null!;
    public List<CallResult> SubCalls { get; init; } = null!;
}
