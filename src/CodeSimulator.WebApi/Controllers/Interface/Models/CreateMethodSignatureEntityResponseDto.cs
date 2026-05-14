namespace CodeSimulator.WebApi.Controllers.Interface.Models;

public sealed record CreateMethodSignatureEntityResponseDto
{
    public Guid Id { get; }

    public CreateMethodSignatureEntityResponseDto(Guid methodSignatureEntityId)
    {
        Id = methodSignatureEntityId;
    }
}
