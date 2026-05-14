using CodeSimulator.BusinessLogic.Class.Entities;

namespace CodeSimulator.WebApi.Controllers.Class.Models;

public sealed record GetClassEntityResponseDto
{
    public string Id { get; }
    public string Name { get; }
    public string? Inheritance { get; }
    public string? BaseClassName { get; }
    public string? BaseNamespaceName { get; }

    public GetClassEntityResponseDto(ClassEntity classEntity)
    {
        Id = classEntity.Id.ToString();
        Name = classEntity.Name;
        Inheritance = classEntity.Inheritance.ToString();
        BaseClassName = classEntity.BaseClass?.Name;
        BaseNamespaceName = classEntity.BaseNamespace?.Name;
    }
}
