using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.MethodExecution.Entities;

public sealed record ParameterResult
{
    public string Name { get; init; } = null!;
    public string InstanceDataTypeName { get; init; } = null!;

    public ParameterResult(ParameterEntity parameterEntity)
    {
        Name = parameterEntity.Name;
        InstanceDataTypeName = parameterEntity.InstantiatedType.Name;
    }
}
