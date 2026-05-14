using System.Net;
using System.Text;
using Assembly.Abstractions;
using Assembly.Abstractions.Models;

namespace HTMLTransformerPlugin;

public class HtmlTransformer
    : IResponseTransformer
{
    public string Name => "HTML";
    public string ContentType => "text/html";

    public string Transform(ExecuteResultDto context)
    {
        var sb = new StringBuilder();

        sb.AppendLine("<div class=\"execution-result\">");
        sb.AppendLine($"  <p>{Escape(context.ClassReferenceName)}.{Escape(context.MethodName)}({FormatParams(context.Parameters)}) &rarr; " +
                      $"{Escape(context.ClassWithMethodImplementationName)}.{Escape(context.MethodName)}({FormatParams(context.Parameters)})</p>");
        sb.AppendLine("  <ul>");
        foreach(var call in context.Call)
        {
            AppendCall(sb, call, 2);
        }

        sb.AppendLine("  </ul>");
        sb.AppendLine("</div>");

        return sb.ToString().TrimEnd();
    }

    private static void AppendCall(StringBuilder sb, CallResultDto call, int indentLevel)
    {
        var indent = new string(' ', indentLevel * 2);
        sb.AppendLine($"{indent}<li>");
        sb.AppendLine($"{indent}  <p>{Escape(call.InvocationForm)}.{Escape(call.MethodName)}({FormatParams(call.Parameters)}) &rarr; " +
                      $"{Escape(call.InvokedClassName)}.{Escape(call.MethodName)}({FormatParams(call.Parameters)})</p>");

        if(call.SubCalls.Any())
        {
            sb.AppendLine($"{indent}  <ul>");
            foreach(var sub in call.SubCalls)
            {
                AppendCall(sb, sub, indentLevel + 2);
            }

            sb.AppendLine($"{indent}  </ul>");
        }

        sb.AppendLine($"{indent}</li>");
    }

    private static string FormatParams(IEnumerable<ParameterResultDto> parameters)
    {
        if(parameters == null || !parameters.Any())
        {
            return string.Empty;
        }

        return string.Join(", ",
            parameters.Select(p => $"{Escape(p.InstanceDataTypeName)} {Escape(p.Name)}"));
    }

    private static string Escape(string text)
    {
        return string.IsNullOrEmpty(text)
            ? string.Empty
            : WebUtility.HtmlEncode(text);
    }
}
