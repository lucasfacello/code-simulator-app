using System.Runtime.Loader;
using ArgumentOutOfRangeException = System.ArgumentOutOfRangeException;

namespace Assembly.Loader;

public sealed class PluginLoader<TInterface>(string path)
    : IPluginLoader<TInterface>
    where TInterface : class
{
    private List<Type> _implementations = [];

    private void LoadImplementations()
    {
        var impls = new List<Type>();

        foreach(var dll in Directory.EnumerateFiles(path, "*.dll"))
        {
            var asm = AssemblyLoadContext.Default.LoadFromAssemblyPath(dll);
            impls.AddRange(
                asm
                    .GetExportedTypes()
                    .Where(t => typeof(TInterface).IsAssignableFrom(t)
                                && !t.IsInterface
                                && !t.IsAbstract));
        }

        _implementations = impls
            .GroupBy(t => t.FullName)
            .Select(g => g.First())
            .ToList();
    }

    public List<TInterface> GetImplementations()
    {
        LoadImplementations();

        return _implementations
            .ConvertAll(t => Activator.CreateInstance(t) as TInterface)
            .Where(t => t is not null)
            .ToList();
    }

    public TInterface GetImplementation(string prop, string value, params object[] args)
    {
        LoadImplementations();
        foreach(var type in _implementations)
        {
            if(Activator.CreateInstance(type, args) is not TInterface candidate)
            {
                continue;
            }

            if(type.GetProperty(prop)?.GetValue(candidate)?.ToString()
                    .Equals(value, StringComparison.OrdinalIgnoreCase) ?? true)
            {
                return candidate as TInterface
                       ?? throw new InvalidOperationException(
                           $"El transformador '{value}' no implementa correctamente {typeof(TInterface).Name}");
            }
        }

        throw new ArgumentOutOfRangeException(
            nameof(value),
            $"No implementation found for '{value}'");
    }
}
