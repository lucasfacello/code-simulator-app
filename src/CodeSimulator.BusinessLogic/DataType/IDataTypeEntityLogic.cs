using CodeSimulator.BusinessLogic.DataType.Entities;

namespace CodeSimulator.BusinessLogic.DataType;

public interface IDataTypeEntityLogic
{
    DataTypeEntity GetDataTypeByName(string name);
    DataTypeEntity GetDataTypeByNameWithVoid(string name);
}
