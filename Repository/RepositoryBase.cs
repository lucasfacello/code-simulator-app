using CodeSimulator.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Repository;

public class RepositoryBase<T>(DbContext dbContext) : IRepository<T>
    where T : class
{
    private readonly DbSet<T> _entities = dbContext.Set<T>();

    public void Create(T entity) =>
        _entities.Add(entity);

    public void Update(T entity) =>
        _entities.Update(entity);

    public void Delete(T entity) =>
        _entities.Remove(entity);

    public bool Exists(Func<T, bool> predicate) =>
        _entities.Any(predicate);

    public List<T> GetAll() =>
        _entities.ToList();

    public void SaveChanges() =>
        dbContext.SaveChanges();

    public T GetById(Guid id) =>
        _entities.Find(id);
}
