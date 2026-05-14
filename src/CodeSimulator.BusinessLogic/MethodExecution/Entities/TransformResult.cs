namespace CodeSimulator.BusinessLogic.MethodExecution.Entities;

public sealed record TransformResult
{
    public string TransformationResult { get; init; } = null!;
    public string ContentType { get; init; } = null!;

    public TransformResult(string result, string contentType)
    {
        TransformationResult = result;
        ContentType = contentType;
    }
}
