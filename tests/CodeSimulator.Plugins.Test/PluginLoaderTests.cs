using Assembly.Abstractions;
using Assembly.Loader;
using CodeSimulator.BusinessLogic.MethodExecution.Default;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CodeSimulator.Plugins.Test;
[TestClass]
public class PluginLoaderTests
{
    private string _tempPluginDir = null!;
    private PluginLoader<IResponseTransformer> _loader = null!;

    [TestInitialize]
    public void SetUp()
    {
        _tempPluginDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempPluginDir);

        var pluginPath = typeof(PlainTextTransformer).Assembly.Location;
        File.Copy(pluginPath, Path.Combine(_tempPluginDir, "PlainText.dll"));

        _loader = new PluginLoader<IResponseTransformer>(_tempPluginDir);
    }

    [TestCleanup]
    public void TearDown()
    {
        Directory.Delete(_tempPluginDir, recursive: true);
    }

    [TestMethod]
    public void GetImplementations_ShouldReturnExactlyOnePlainTextTransformer()
    {
        var implementations = _loader.GetImplementations();

        implementations.Should().HaveCount(1, "sólo hay un plugin en la carpeta")
            .And.AllBeAssignableTo<IResponseTransformer>();

        var plugin = implementations.Single();
        plugin.Name.Should().Be("PlainText");
        plugin.ContentType.Should().Be("text/plain");

        plugin.GetType().FullName
            .Should().Be(typeof(PlainTextTransformer).FullName,
                "el plugin encontrado debe ser PlainTextTransformer");
    }

    [TestMethod]
    public void GetImplementation_ByNamePlainText_ShouldReturnCorrectTransformer()
    {
        var transformer = _loader.GetImplementation("Name", "PlainText");

        transformer.Should().NotBeNull();
        transformer.Name.Should().Be("PlainText");
        transformer.ContentType.Should().Be("text/plain");
        transformer.GetType().FullName
            .Should().Be(typeof(PlainTextTransformer).FullName);
    }

    [TestMethod]
    public void GetImplementation_InvalidName_ShouldThrowArgumentOutOfRangeException()
    {
        Action act = () => _loader.GetImplementation("Name", "NoExisteEstePlugin");

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithMessage("*No implementation found*");
    }

    [TestMethod]
    public void GetImplementations_WhenNoPluginsOnDisk_ShouldReturnDefaultPlainTextTransformer()
    {
        var loader = new PluginLoader<IResponseTransformer>(_tempPluginDir);
        var list = loader.GetImplementations();

        list.Should().HaveCount(1, "porque si no hay ningún plugin en disco, cargamos el PlainTextTransformer por defecto");
    }

    [TestMethod]
    public void GetImplementations_WithDuplicatePluginDlls_ShouldReturnOneInstance()
    {
        var pluginPath = typeof(PlainTextTransformer).Assembly.Location;
        File.Copy(pluginPath, Path.Combine(_tempPluginDir, "p1.dll"));
        File.Copy(pluginPath, Path.Combine(_tempPluginDir, "p2.dll"));

        var list = new PluginLoader<IResponseTransformer>(_tempPluginDir)
            .GetImplementations();

        list.Should().HaveCount(1, "porque el GroupBy quita duplicados por FullName");
    }

    [TestMethod]
    public void GetImplementation_CaseInsensitiveName_ShouldStillMatch()
    {
        var pluginPath = typeof(PlainTextTransformer).Assembly.Location;
        File.Copy(pluginPath, Path.Combine(_tempPluginDir, "pt.dll"));

        var transformer = new PluginLoader<IResponseTransformer>(_tempPluginDir)
            .GetImplementation("Name", "plaintext");

        transformer.Should().NotBeNull();
        transformer.Name.Should().Be("PlainText");
    }
}
