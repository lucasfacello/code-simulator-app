namespace Assembly.Abstractions.Models;

public sealed record ExecuteResultDto
{
    public string ClassReferenceName { get; set; } = null!;
    public string MethodName { get; set; } = null!;
    public List<ParameterResultDto> Parameters { get; set; } = null!;
    public string ClassWithMethodImplementationName { get; set; } = null!;
    public List<CallResultDto> Call { get; set; } = null!;
}
