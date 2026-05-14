using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Exceptions;

namespace CodeSimulator.BusinessLogic.DataType;

public sealed class DataTypeEntityLogic(
    IDataTypeEntityRepository dataTypeEntityRepository)
    : IDataTypeEntityLogic
{
    public DataTypeEntity GetDataTypeByName(string name)
    {
        var result = GetDataTypeByNameWithVoid(name);

        if(result.Name == "void")
        {
            throw new ArgumentOutOfRangeException(
                paramName: null,
                message: $"Data type with name '{name}' does not exist.");
        }

        return result;
    }

    public DataTypeEntity GetDataTypeByNameWithVoid(string name)
    {
        if(!Exists(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new EntityNotFoundException($"Data type with name '{name}' does not exist.");
        }

        return dataTypeEntityRepository.GetDataTypeByName(name);
    }

    private bool Exists(Func<DataTypeEntity, bool> predicate)
    {
        return dataTypeEntityRepository.Exists(predicate);
    }
}
