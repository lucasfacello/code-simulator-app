namespace Assembly.Loader;

public interface IPluginLoader<T>
    where T : class
{
    List<T> GetImplementations();
    T GetImplementation(string prop, string value, params object[] args);
}
