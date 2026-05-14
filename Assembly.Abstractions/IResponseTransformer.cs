using Assembly.Abstractions.Models;

namespace Assembly.Abstractions;

public interface IResponseTransformer
{
    string Name { get; }
    string ContentType { get; }
    string Transform(ExecuteResultDto context);
}
