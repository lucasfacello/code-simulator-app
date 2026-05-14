using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.WebApi.Controllers.Interface.Models;

namespace CodeSimulator.WebApi.Controllers.Method.Models;

public sealed record GetAllClassMethodsResponseDto
{
    public string MethodImplementationId { get; }
    public string MethodSignatureId { get; }
    public string Name { get; }
    public string ReturnTypeName { get; }
    public string InheritanceType { get; }
    public string Access { get; }
    public string Scope { get; }
    public List<ParameterDto> Parameters { get; }

    public GetAllClassMethodsResponseDto(MethodImplementationEntity methodImplementationEntity)
    {
        MethodImplementationId = methodImplementationEntity.Id.ToString();
        MethodSignatureId = methodImplementationEntity.MethodSignatureId.ToString();
        Name = methodImplementationEntity.MethodSignature.Name;
        ReturnTypeName = methodImplementationEntity.MethodSignature.ReturnType.Name;
        InheritanceType = methodImplementationEntity.InheritanceType.ToString();
        Access = methodImplementationEntity.Access.ToString();
        Scope = methodImplementationEntity.Scope.ToString();
        Parameters = methodImplementationEntity.MethodSignature.Parameters
            .Select(p => new ParameterDto(p)).ToList();
    }
}
