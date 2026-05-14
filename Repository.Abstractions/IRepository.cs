namespace CodeSimulator.Repository.Abstractions;

public interface IRepository<T>
    where T : class
{
    void Create(T entity);
    void Update(T entity);
    void Delete(T entity);
    bool Exists(Func<T, bool> predicate);
    List<T> GetAll();
    void SaveChanges();
    T GetById(Guid id);
}
