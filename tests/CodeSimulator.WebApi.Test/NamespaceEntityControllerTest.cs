using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.WebApi.Controllers.Namespaces;
using CodeSimulator.WebApi.Controllers.Namespaces.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public sealed class NamespaceEntityControllerTest
{
    private Mock<INamespaceEntityLogic> _namespaceEntityLogicMock = null!;
    private NamespaceEntityController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _namespaceEntityLogicMock = new Mock<INamespaceEntityLogic>(MockBehavior.Strict);
        _controller = new NamespaceEntityController(
            _namespaceEntityLogicMock.Object);
    }

    #region Create
    [TestMethod]
    public void CreateShouldReturnCreatedWhenNamespaceIsCreated()
    {
        var request = new CreateNamespaceEntityRequestDto
        {
            Name = "TestNamespace",
            BaseNamespaceName = "BaseNamespace"
        };

        var expectedNamespace = new NamespaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace"
        };

        _namespaceEntityLogicMock
            .Setup(logic => logic.Create(It.Is<CreateNamespaceEntityArgs>(args =>
                args.Name == request.Name && args.BaseNamespaceName == request.BaseNamespaceName)))
            .Returns(expectedNamespace.Id);

        var result = _controller.Create(request) as CreatedResult;

        result.Should().BeOfType<CreatedResult>();
        result.Location.Should().Be($"/namespaces/{expectedNamespace.Id}");
        var responseDto = result.Value as CreateNamespaceEntityResponseDto;
        responseDto.Should().NotBeNull();
        responseDto.Id.Should().Be(expectedNamespace.Id);
    }
    #endregion

    #region GetAll
    [TestMethod]
    public void GetAllShouldReturnOkWithNamespaces()
    {
        var namespaces = new List<NamespaceEntity>
        {
            new NamespaceEntity
            {
                Id = Guid.NewGuid(), Name = "Namespace1"
            },
            new NamespaceEntity
            {
                Id = Guid.NewGuid(), Name = "Namespace2", BaseNamespace = PredefinedNamespaceEntities.System
            }
        };

        _namespaceEntityLogicMock
            .Setup(logic => logic.GetAll())
            .Returns(namespaces);

        var result = _controller.GetAll() as OkObjectResult;

        result.Should().BeOfType<OkObjectResult>();
        var responseDtos = result.Value as List<GetAllNamespaceEntityResponseDto>;
        responseDtos.Should().NotBeNull();
        responseDtos.Should().HaveCount(namespaces.Count);
        responseDtos.Should().OnlyContain(dto => namespaces.Any(ns => ns.Name == dto.Name));
        responseDtos.Should().Contain(dto => dto.BaseNamespaceName == PredefinedNamespaceEntities.System.Name);
    }
    #endregion
}
