using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.DataType.Entities;

namespace CodeSimulator.Persistence;

public class DataTypeEntityRepository(CodeSimulatorDbContext dbContext)
    : IDataTypeEntityRepository
{
    public DataTypeEntity GetDataTypeByName(string name)
    {
        var primitiveType = dbContext.PrimitiveTypeEntities
            .FirstOrDefault(x => x.Name == name);
        if(primitiveType != null)
        {
            return primitiveType;
        }

        var classType = dbContext.ClassEntities
            .FirstOrDefault(x => x.Name == name);
        if(classType != null)
        {
            return classType;
        }

        return dbContext.InterfaceEntities
            .FirstOrDefault(x => x.Name == name);
    }

    public bool Exists(Func<DataTypeEntity, bool> predicate)
    {
        return dbContext.PrimitiveTypeEntities.Any(predicate)
               || dbContext.ClassEntities.Any(predicate)
               || dbContext.InterfaceEntities.Any(predicate);
    }
}
