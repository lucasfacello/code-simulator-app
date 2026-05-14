namespace CodeSimulator.BusinessLogic.MethodExecution.Entities;

public sealed record ExecuteResult
{
    public string ClassReferenceName { get; set; } = null!;
    public string MethodName { get; set; } = null!;
    public List<ParameterResult> Parameters { get; set; } = null!;
    public string ClassWithMethodImplementationName { get; set; } = null!;
    public List<CallResult> Call { get; set; } = null!;
}
