using Assembly.Abstractions;
using CodeSimulator.BusinessLogic.MethodExecution.Entities;

namespace CodeSimulator.BusinessLogic.MethodExecution;

public interface IMethodExecutionLogic
{
    TransformResult Execute(ExecuteMethodEntityArgs args);
    List<IResponseTransformer> GetAvailablePlugins();
}
