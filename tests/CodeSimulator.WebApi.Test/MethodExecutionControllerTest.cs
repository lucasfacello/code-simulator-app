using System.Text.Json;
using Assembly.Abstractions;
using CodeSimulator.BusinessLogic.MethodExecution;
using CodeSimulator.BusinessLogic.MethodExecution.Entities;
using CodeSimulator.WebApi.Controllers.Execute;
using CodeSimulator.WebApi.Controllers.Execute.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public sealed class MethodExecutionControllerTest
{
    private MethodExecutionController _methodExecutionController = null!;
    private Mock<IMethodExecutionLogic> _methodExecutionLogic = null!;

    [TestInitialize]
    public void Setup()
    {
        _methodExecutionLogic = new Mock<IMethodExecutionLogic>(MockBehavior.Strict);
        _methodExecutionController = new MethodExecutionController(
            _methodExecutionLogic.Object);
    }

    #region ExecuteMethod
    [TestMethod]
    public void ExecuteMethodShouldReturnExecutionTrace()
    {
        var classReferenceId = Guid.NewGuid();
        var classObjectId = Guid.NewGuid();

        var request = new ExecuteMethodEntityRequestDto
        {
            ReferenceTypeId = classReferenceId.ToString(),
            ObjectTypeId = classObjectId.ToString(),
            MethodId = "MethodId",
            PluginName = "DefaultPlugin",
            ParameterInstances = []
        };

        var expectedTrace = new List<string>
        {
            "Clase1.metodo1(Clase2 obj2)",
            "this.Metodo2()",
            "obj2.Metodo3()",
            "objClase3.Metodo4()",
            "base.metodo5()"
        };

        var expectedJson = JsonSerializer.Serialize(expectedTrace);

        _methodExecutionLogic
            .Setup(m => m.Execute(It.Is<ExecuteMethodEntityArgs>(a =>
                a.ReferenceTypeId == request.ReferenceTypeId &&
                a.ObjectTypeId == request.ObjectTypeId &&
                a.MethodId == request.MethodId &&
                a.PluginName == request.PluginName)))
            .Returns(new TransformResult(expectedJson, "application/json"));

        var result = _methodExecutionController.ExecuteMethod(request);

        result.Should().BeOfType<ContentResult>();
        var contentResult = (ContentResult)result;

        contentResult.ContentType.Should().Be("application/json");
        contentResult.Content.Should().Be(expectedJson);
    }
    #endregion

    #region GetAvailablePlugins
    [TestMethod]
    public void GetAvailablePluginsShouldReturnListOfDtos()
    {
        var transformerA = new Mock<IResponseTransformer>();

        transformerA
            .SetupGet(t => t.Name)
            .Returns("PluginA");

        transformerA
            .SetupGet(t => t.ContentType)
            .Returns("application/json");

        var transformerB = new Mock<IResponseTransformer>();

        transformerB
            .SetupGet(t => t.Name)
            .Returns("PluginB");

        transformerB
            .SetupGet(t => t.ContentType)
            .Returns("text/plain");

        var transformers = new List<IResponseTransformer>
        {
            transformerA.Object,
            transformerB.Object
        };

        _methodExecutionLogic
            .Setup(m => m.GetAvailablePlugins())
            .Returns(transformers);

        var expectedDtos = transformers
            .Select(t => new AvailablePluginsDto(t))
            .ToList();

        var actionResult = _methodExecutionController.GetAvailablePlugins();

        actionResult.Should().BeEquivalentTo(expectedDtos);
    }
    #endregion
}
