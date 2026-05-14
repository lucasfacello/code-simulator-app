namespace Assembly.Abstractions.Models;

public sealed record CallResultDto
{
    public string InvocationForm { get; init; } = null!;
    public string InvokedClassName { get; init; } = null!;
    public string MethodName { get; init; } = null!;
    public List<ParameterResultDto> Parameters { get; init; } = null!;
    public List<CallResultDto> SubCalls { get; init; } = null!;
}
