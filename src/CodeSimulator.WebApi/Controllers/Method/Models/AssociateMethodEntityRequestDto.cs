namespace CodeSimulator.WebApi.Controllers.Method.Models;

public sealed record AssociateMethodEntityRequestDto
{
    public required string MethodToInvokeId { get; init; }
}
