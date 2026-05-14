using CodeSimulator.BusinessLogic.Key.Entities;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.Key;

public sealed class KeyEntityValidator(IRepository<KeyEntity> repository) : IKeyEntityValidator
{
    private readonly IRepository<KeyEntity> _repository =
        repository ?? throw new ArgumentNullException(nameof(repository));

    public bool IsValid(string key)
    {
        return !string.IsNullOrWhiteSpace(key) && _repository.Exists(k => k.ApiKey == key);
    }
}
