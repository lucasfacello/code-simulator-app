using CodeSimulator.BusinessLogic.DataType.Entities;

namespace CodeSimulator.BusinessLogic.DataType;

public interface IDataTypeEntityRepository
{
    DataTypeEntity GetDataTypeByName(string name);
    bool Exists(Func<DataTypeEntity, bool> predicate);
}
