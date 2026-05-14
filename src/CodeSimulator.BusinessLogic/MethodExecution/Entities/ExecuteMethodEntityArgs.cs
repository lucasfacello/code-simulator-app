namespace CodeSimulator.BusinessLogic.MethodExecution.Entities;

public sealed record ExecuteMethodEntityArgs
{
    public string ReferenceTypeId { get; }
    public string ObjectTypeId { get; }
    public string MethodId { get; }
    public string? PluginName { get; }
    public List<ExecuteParameterInstance> ParameterInstances { get; }

    public ExecuteMethodEntityArgs(
        string referenceTypeId,
        string objectTypeId,
        string methodId,
        string? pluginName,
        List<ExecuteParameterInstance>? parameterInstances = null)
    {
        ReferenceTypeId = referenceTypeId;
        ObjectTypeId = objectTypeId;
        MethodId = methodId;
        PluginName = pluginName;
        ParameterInstances = parameterInstances ?? [];
    }
}
