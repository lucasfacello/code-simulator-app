using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.WebApi.Controllers.Interface.Models;

public sealed record CreateMethodSignatureEntityRequestDto
{
    public required string Name { get; init; }
    public required string ReturnTypeName { get; init; }
    public CreateMethodSignatureEntityArgs Args()
    {
        return new CreateMethodSignatureEntityArgs(
            Name,
            ReturnTypeName);
    }
}
