using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using CodeSimulator.WebApi.Controllers.Parameter;
using CodeSimulator.WebApi.Controllers.Parameter.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public sealed class ParameterEntityControllerTest
{
    private Mock<IParameterEntityLogic> _parameterEntityLogicMock = null!;
    private ParameterEntityController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _parameterEntityLogicMock = new Mock<IParameterEntityLogic>(MockBehavior.Strict);
        _controller = new ParameterEntityController(_parameterEntityLogicMock.Object);
    }

    #region ParameterEntity

    [TestMethod]
    public void AddParameterShouldReturnCreatedResultWhenParameterIsCreated()
    {
        var methodEntityId = Guid.NewGuid().ToString();

        var request = new CreateParameterEntityRequestDto
        {
            Name = "paramName",
            DataTypeName = "int"
        };

        var expectedParameter = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            DataTypeId = Guid.NewGuid(),
            DataType = PredefinedPrimitiveTypeEntities.Int,
            MethodSignatureAssociatedId = Guid.NewGuid(),
            MethodSignatureAssociated = new MethodSignatureEntity { Name = "TestMethod" }
        };

        _parameterEntityLogicMock
            .Setup(m => m.Create(It.IsAny<CreateParameterEntityArgs>(), methodEntityId))
            .Returns(expectedParameter);

        var response = _controller.AddParameter(methodEntityId, request);

        response.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)response;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<CreateParameterEntityResponseDto>();

        var responseDto = (CreateParameterEntityResponseDto)createdResult.Value;
        responseDto.Id.Should().Be(expectedParameter.Id);
    }

    #endregion
}
