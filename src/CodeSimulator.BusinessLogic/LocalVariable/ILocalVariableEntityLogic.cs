using CodeSimulator.BusinessLogic.LocalVariable.Entities;

namespace CodeSimulator.BusinessLogic.LocalVariable;

public interface ILocalVariableEntityLogic
{
    LocalVariableEntity Create(CreateLocalVariableEntityArgs entityArgs, string methodEntityId);
}
