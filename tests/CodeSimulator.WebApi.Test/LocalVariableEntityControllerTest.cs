using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.LocalVariable;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.WebApi.Controllers.LocalVariable;
using CodeSimulator.WebApi.Controllers.LocalVariable.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public sealed class LocalVariableEntityControllerTest
{
    private LocalVariableEntityController _localVariableEntityController = null!;
    private Mock<ILocalVariableEntityLogic> _localVariableEntityLogicMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _localVariableEntityLogicMock = new Mock<ILocalVariableEntityLogic>(MockBehavior.Strict);
        _localVariableEntityController = new LocalVariableEntityController(
            _localVariableEntityLogicMock.Object);
    }

    #region LocalVariableEntity

    [TestMethod]
    public void AddLocalVariableShouldReturnCreatedResultWhenLocalVariableIsCreated()
    {
        var methodEntityId = Guid.NewGuid().ToString();

        var request = new CreateLocalVariableEntityRequestDto
        {
            Name = "localVariableName",
            DataTypeName = "int"
        };

        var expectedLocalVariable = new LocalVariableEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            DataTypeId = Guid.NewGuid(),
            DataType = PredefinedPrimitiveTypeEntities.Int,
            MethodImplementationId = Guid.NewGuid(),
            MethodImplementationAssociated = new MethodImplementationEntity()
        };

        _localVariableEntityLogicMock
            .Setup(m => m.Create(It.IsAny<CreateLocalVariableEntityArgs>(), methodEntityId))
            .Returns(expectedLocalVariable);

        var response = _localVariableEntityController.AddLocalVariable(methodEntityId, request);

        response.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)response;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<CreateLocalVariableEntityResponseDto>();
        var responseDto = (CreateLocalVariableEntityResponseDto)createdResult.Value;
        responseDto.Should().NotBeNull();
        responseDto.Id.Should().Be(expectedLocalVariable.Id);
    }

    #endregion
}
