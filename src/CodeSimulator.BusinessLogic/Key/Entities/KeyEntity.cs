using System.ComponentModel.DataAnnotations;

namespace CodeSimulator.BusinessLogic.Key.Entities;

public sealed class KeyEntity
{
    [Key]
    public string ApiKey { get; init; } = null!;
}
