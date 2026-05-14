using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Namespace.Entities;

namespace CodeSimulator.BusinessLogic.Namespace.Validator;

public sealed class NamespaceEntityValidator(INamespaceEntityRepository namespaceEntityRepository)
    : INamespaceEntityValidator
{
    public void CreateValidations(CreateNamespaceEntityArgs args)
    {
        EnsureNamespaceEntityDoesNotExist(args.Name);
        EnsureBaseNamespaceExists(args.BaseNamespaceName);
    }

    private void EnsureNamespaceEntityDoesNotExist(string name)
    {
        if(!NamespaceExistsByName(name))
        {
            return;
        }

        throw new EntityAlreadyExistsException($"Namespace with name '{name}' already exists.");
    }

    private void EnsureBaseNamespaceExists(string? baseNamespaceName)
    {
        if(string.IsNullOrWhiteSpace(baseNamespaceName) || IsValidBaseNamespace(baseNamespaceName))
        {
            return;
        }

        throw new EntityNotFoundException($"Base namespace '{baseNamespaceName}' was not found.");
    }

    private bool NamespaceExistsByName(string name) =>
        Exists(c => AreSameName(c.Name, name));

    private static bool AreSameName(string a, string b) =>
        a.Equals(b, StringComparison.OrdinalIgnoreCase);

    private bool Exists(Func<NamespaceEntity, bool> predicate) =>
        namespaceEntityRepository.Exists(predicate);

    private bool IsValidBaseNamespace(string baseNamespaceName) =>
        NamespaceExistsByName(baseNamespaceName);
}
