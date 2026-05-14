namespace Assembly.Abstractions.Models;

public sealed record ParameterResultDto
{
    public string Name { get; init; } = null!;
    public string InstanceDataTypeName { get; init; } = null!;
}
