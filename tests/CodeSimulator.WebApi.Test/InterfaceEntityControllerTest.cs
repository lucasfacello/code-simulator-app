using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using CodeSimulator.WebApi.Controllers.Interface;
using CodeSimulator.WebApi.Controllers.Interface.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public sealed class InterfaceEntityControllerTest
{
    private InterfaceEntityController _interfaceEntityController = null!;
    private Mock<IInterfaceEntityLogic> _interfaceEntityLogicMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _interfaceEntityLogicMock = new Mock<IInterfaceEntityLogic>(MockBehavior.Strict);
        _interfaceEntityController = new InterfaceEntityController(_interfaceEntityLogicMock.Object);
    }

    #region Create
    [TestMethod]
    public void CreateShouldReturnCreatedStatus()
    {
        var namespaceName = PredefinedNamespaceEntities.System.Name;

        var request = new CreateInterfaceEntityRequestDto
        {
            Name = "ITestInterface",
            BaseNamespaceName = namespaceName
        };

        var newId = Guid.NewGuid();

        _interfaceEntityLogicMock
            .Setup(x => x.Create(It.IsAny<CreateInterfaceEntityArgs>()))
            .Returns(newId);

        var result = _interfaceEntityController.Create(request);

        result.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)result;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<CreateInterfaceEntityResponseDto>();

        var responseDto = (CreateInterfaceEntityResponseDto)createdResult.Value;
        responseDto.InterfaceEntityId.Should().Be(newId);
    }
    #endregion

    #region AddMethodSignature
    [TestMethod]
    public void AddMethodSignatureShouldReturnCreatedStatus()
    {
        var interfaceEntityId = Guid.NewGuid().ToString();
        var request = new CreateMethodSignatureEntityRequestDto
        {
            Name = "TestMethod",
            ReturnTypeName = "void"
        };

        var newId = Guid.NewGuid();

        _interfaceEntityLogicMock
            .Setup(x => x.AddMethodSignature(It.IsAny<CreateMethodSignatureEntityArgs>(), interfaceEntityId))
            .Returns(newId);

        var result = _interfaceEntityController.AddMethodSignature(interfaceEntityId, request);

        result.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)result;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<CreateMethodSignatureEntityResponseDto>();

        var responseDto = (CreateMethodSignatureEntityResponseDto)createdResult.Value;
        responseDto.Id.Should().Be(newId);
    }
    #endregion

    #region Delete
    [TestMethod]
    public void DeleteShouldDeleteInterfaceEntity()
    {
        var interfaceEntityId = Guid.NewGuid().ToString();

        _interfaceEntityLogicMock
            .Setup(x => x.Delete(interfaceEntityId));

        _interfaceEntityController.Delete(interfaceEntityId);

        _interfaceEntityLogicMock.Verify(x => x.Delete(interfaceEntityId), Times.Once);
    }
    #endregion

    #region GetAllInterfaces
    [TestMethod]
    public void GetAllInterfacesShouldReturnAllInterfaces()
    {
        var idITest1 = Guid.NewGuid();
        var idITest2 = Guid.NewGuid();

        var interfaceEntities = new List<InterfaceEntity>
        {
            new() { Id = idITest1, Name = "ITest1", BaseNamespace = PredefinedNamespaceEntities.System },
            new() { Id = idITest2, Name = "ITest2", BaseNamespace = PredefinedNamespaceEntities.System }
        };

        _interfaceEntityLogicMock
            .Setup(x => x.GetAll())
            .Returns(interfaceEntities);

        var result = _interfaceEntityController.GetAllInterfaces();

        result.Count.Should().Be(2);
        result.Should().Contain(x => x.Name == "ITest1");
        result.Should().Contain(x => x.Name == "ITest2");
        result.Should().Contain(x => x.Id == idITest1.ToString());
        result.Should().Contain(x => x.Id == idITest2.ToString());
        result.Should().Contain(x => x.BaseNamespaceName == PredefinedNamespaceEntities.System.Name);
    }
    #endregion

    #region GetAllMethodSignaturesFromInterface
    [TestMethod]
    public void GetAllMethodSignaturesFromInterfaceShouldReturnAllMethodSignatures()
    {
        var interfaceEntityId = Guid.NewGuid().ToString();
        var methodSignatures = new List<MethodSignatureEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Method1",
                ReturnType = PredefinedPrimitiveTypeEntities.Bool,
                Parameters = [new ParameterEntity
                {
                    Name = "param1", DataType = PredefinedPrimitiveTypeEntities.Int
                }

                ]
            },
            new() { Id = Guid.NewGuid(), Name = "Method2", ReturnType = PredefinedPrimitiveTypeEntities.Int }
        };

        _interfaceEntityLogicMock
            .Setup(x => x.GetAllMethodSignatures(interfaceEntityId))
            .Returns(methodSignatures);

        var result = _interfaceEntityController.GetAllMethodSignaturesFromInterface(interfaceEntityId);

        result.Count.Should().Be(2);
        result.Should().Contain(x => x.Name == "Method1");
        result.Should().Contain(x => x.Name == "Method2");
        result.Should().Contain(x => x.ReturnTypeName == PredefinedPrimitiveTypeEntities.Bool.Name);
        result.Should().Contain(x => x.ReturnTypeName == PredefinedPrimitiveTypeEntities.Int.Name);
        result.Should().Contain(x => x.Id == methodSignatures[0].Id.ToString());
        result.Should().Contain(x => x.Id == methodSignatures[1].Id.ToString());
        result.Should().Contain(x => x.Parameters.Count == 1);
        result.Should().Contain(x => x.Parameters.Any(p => p.Name == "param1" && p.DataTypeName == PredefinedPrimitiveTypeEntities.Int.Name));
    }
    #endregion
}
