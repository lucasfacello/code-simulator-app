using Assembly.Abstractions;

namespace CodeSimulator.WebApi.Controllers.Execute.Models;

public sealed record AvailablePluginsDto
{
    public string Name { get; init; }
    public string ContentType { get; init; }

    public AvailablePluginsDto(IResponseTransformer plugins)
    {
        Name = plugins.Name;
        ContentType = plugins.ContentType;
    }
}
