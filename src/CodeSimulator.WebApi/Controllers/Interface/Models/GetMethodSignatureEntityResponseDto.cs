using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.WebApi.Controllers.Interface.Models;

public sealed record GetMethodSignatureEntityResponseDto
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string ReturnTypeName { get; init; }
    public List<ParameterDto> Parameters { get; init; }

    public GetMethodSignatureEntityResponseDto(MethodSignatureEntity methodSignatureEntity)
    {
        Id = methodSignatureEntity.Id.ToString();
        Name = methodSignatureEntity.Name;
        ReturnTypeName = methodSignatureEntity.ReturnType.Name;
        Parameters = methodSignatureEntity.Parameters
            .Select(p => new ParameterDto(p))
            .ToList();
    }
}
