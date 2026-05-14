using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.WebApi.Controllers.Method.Models;

public sealed record CreateMethodImplementationEntityResponseDto
{
    public Guid MethodSignatureId { get; }
    public Guid MethodImplementationId { get; }

    public CreateMethodImplementationEntityResponseDto(
        MethodImplementationEntity methodImplementationEntity)
    {
        MethodSignatureId = methodImplementationEntity.MethodSignatureId;
        MethodImplementationId = methodImplementationEntity.Id;
    }
}
