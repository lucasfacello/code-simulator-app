using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.Parameter;

public interface IParameterEntityLogic
{
    ParameterEntity Create(CreateParameterEntityArgs entityArgs, string methodSignatureEntityId);
}
