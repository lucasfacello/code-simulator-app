using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.Repository;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence;

public class ClassEntityRepository(CodeSimulatorDbContext dbContext)
    : RepositoryBase<ClassEntity>(dbContext), IClassEntityRepository
{
    public ClassEntity GetClassByName(string name)
    {
        return dbContext.ClassEntities
            .OfType<ClassEntity>().Include(c => c.BaseClass)
            .FirstOrDefault(x => x.Name.Equals(name));
    }

    public ClassEntity GetClassByIdWithAttributes(Guid id)
    {
        return dbContext.ClassEntities
            .Include(c => c.Attributes)
            .ThenInclude(a => a.DataType)
            .FirstOrDefault(x => x.Id == id);
    }

    public ClassEntity GetClassByIdWithMethods(Guid id)
    {
        return dbContext.ClassEntities
            .Include(c => c.MethodImplementations)
                .ThenInclude(m => m.MethodSignature)
                    .ThenInclude(ms => ms.ReturnType)
            .Include(c => c.MethodImplementations)
                .ThenInclude(m => m.MethodSignature)
                    .ThenInclude(ms => ms.Parameters)
                        .ThenInclude(p => p.DataType)
            .FirstOrDefault(x => x.Id == id);
    }

    public ClassEntity GetClassByIdWithBaseClassAndBaseNamespace(Guid id)
    {
        return dbContext.ClassEntities
            .Include(c => c.BaseClass)
            .Include(c => c.BaseNamespace)
            .FirstOrDefault(x => x.Id == id);
    }

    public ClassEntity GetClassByNameWithMethods(string name)
    {
        return dbContext.ClassEntities
            .Include(c => c.MethodImplementations)
            .ThenInclude(m => m.MethodSignature)
            .ThenInclude(ms => ms.ReturnType)
            .Include(c => c.MethodImplementations)
            .ThenInclude(m => m.MethodSignature)
            .ThenInclude(ms => ms.Parameters)
            .FirstOrDefault(x => x.Name.Equals(name));
    }

    public List<ClassEntity> GetAllClassesWithBaseClassAndBaseNamespace()
    {
        return dbContext.ClassEntities
            .Include(c => c.BaseClass)
            .Include(c => c.BaseNamespace)
            .ToList();
    }

    public ClassEntity GetClassByNameWithAttributesAndMethods(string name)
    {
        return dbContext.ClassEntities
            .Include(c => c.Attributes)
            .Include(c => c.MethodImplementations)
            .FirstOrDefault(x => x.Name.Equals(name));
    }

    public List<ClassEntity> GetAllClassesWithAllMethodsAndParameters()
    {
        return dbContext.ClassEntities
            .Include(c => c.MethodImplementations)
            .ThenInclude(m => m.MethodSignature)
            .ThenInclude(ms => ms.Parameters)
            .ToList();
    }

    public List<ClassEntity> GetAllClassesWithAllAttributes()
    {
        return dbContext.ClassEntities
            .Include(c => c.Attributes)
            .ToList();
    }

    public ClassEntity GetClassByIdWithMethodImplementations(Guid id)
    {
        return dbContext.ClassEntities
            .Include(c => c.MethodImplementations)
                .ThenInclude(m => m.MethodSignature)
                    .ThenInclude(ms => ms.Parameters)
            .FirstOrDefault(x => x.Id == id);
    }

    public ClassEntity GetClassByIdWithInheritedInterfaces(Guid id)
    {
        return dbContext.ClassEntities
            .Include(c => c.InheritedInterfaces)
            .FirstOrDefault(x => x.Id == id);
    }

    public ClassEntity GetClassByIdWithInheritedInterfacesAndSignatures(Guid id)
    {
        return dbContext.ClassEntities
            .Include(c => c.InheritedInterfaces)
                .ThenInclude(i => i.MethodSignatures)
                    .ThenInclude(ms => ms.Parameters)
            .FirstOrDefault(x => x.Id == id);
    }
}
