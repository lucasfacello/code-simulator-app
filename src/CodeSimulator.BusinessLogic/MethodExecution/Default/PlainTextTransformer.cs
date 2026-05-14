using System.Text;
using Assembly.Abstractions;
using Assembly.Abstractions.Models;

namespace CodeSimulator.BusinessLogic.MethodExecution.Default;

public sealed class PlainTextTransformer
    : IResponseTransformer
{
    public string Name => "PlainText";
    public string ContentType => "text/plain";

    public string Transform(ExecuteResultDto context)
    {
        var sb = new StringBuilder();

        var rootParams = FormatParams(context.Parameters);
        sb.AppendLine(
            $"{context.ClassReferenceName}.{context.MethodName}({rootParams}) -> " +
            $"{context.ClassWithMethodImplementationName}.{context.MethodName}({rootParams})");

        foreach(var call in context.Call)
        {
            AppendCall(sb, call, 1);
        }

        return sb
            .ToString()
            .TrimEnd('\r', '\n');
    }

    private static void AppendCall(StringBuilder sb, CallResultDto call, int depth)
    {
        var indent = new string(' ', depth * 4);
        var rhsParams = FormatParams(call.Parameters);

        sb.AppendLine(
            $"{indent}{call.InvocationForm}.{call.MethodName}({rhsParams}) -> " +
            $"{call.InvokedClassName}.{call.MethodName}({rhsParams})");

        foreach(var sub in call.SubCalls)
        {
            AppendCall(sb, sub, depth + 1);
        }
    }

    private static string FormatParams(IEnumerable<ParameterResultDto> parameters)
    {
        if(!parameters.Any())
        {
            return string.Empty;
        }

        return string.Join(", ", parameters
            .Select(p => $"{p.InstanceDataTypeName} {p.Name}"));
    }
}
