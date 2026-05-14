using CodeSimulator.BusinessLogic.Class.Entities;

namespace CodeSimulator.WebApi.Controllers.Class.Models;

public sealed record CreateClassEntityResponseDto
{
    public Guid Id { get; }

    public CreateClassEntityResponseDto(ClassEntity classEntity)
    {
        Id = classEntity.Id;
    }
}
