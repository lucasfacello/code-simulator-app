using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.WebApi.Controllers.Class;
using CodeSimulator.WebApi.Controllers.Class.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public class ClassEntityControllerTest
{
    private ClassEntityController _classEntityController = null!;
    private Mock<IClassEntityLogic> _classEntityLogicMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _classEntityLogicMock = new Mock<IClassEntityLogic>(MockBehavior.Strict);
        _classEntityController = new ClassEntityController(
            _classEntityLogicMock.Object);
    }

    #region Create
    [TestMethod]
    public void CreateShouldReturnCreatedResultWhenRequestIsValid()
    {
        var request = new CreateClassEntityRequestDto
        {
            Name = "TestClass",
            Inheritance = "Abstract",
            BaseClassName = " ",
            BaseNamespaceName = " "
        };

        var expectedClassEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object,
            BaseNamespace = PredefinedNamespaceEntities.System
        };

        _classEntityLogicMock
            .Setup(m => m.Create(It.IsAny<CreateClassEntityArgs>()))
            .Returns(expectedClassEntity);

        var response = _classEntityController.Create(request);

        response.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)response;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<CreateClassEntityResponseDto>();
        var responseDto = (CreateClassEntityResponseDto)createdResult.Value;
        responseDto.Should().NotBeNull();
        responseDto.Id.Should().Be(expectedClassEntity.Id);
    }
    #endregion

    #region Delete
    [TestMethod]
    public void DeleteShouldReturnNoContentWhenClassEntityIsDeleted()
    {
        const string classEntityName = "TestClass";

        _classEntityLogicMock
            .Setup(m => m.Delete(classEntityName))
            .Verifiable();

        _classEntityController.Delete(classEntityName);

        _classEntityLogicMock.Verify(m => m.Delete(classEntityName), Times.Once);
    }
    #endregion

    #region GetAllClasses
    [TestMethod]
    public void GetAllShouldReturnOkResultWithClassEntities()
    {
        var classEntities = new List<ClassEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "TestClass1",
                Inheritance = ClassInheritanceType.Abstract,
                BaseClass = PredefinedClassEntities.Object
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "TestClass2",
                Inheritance = ClassInheritanceType.Abstract,
                BaseClass = PredefinedClassEntities.Object
            }
        };

        _classEntityLogicMock
            .Setup(logic => logic.GetAllClassesWithBaseClassAndBaseNamespace())
            .Returns(classEntities);

        var result = _classEntityController.GetAllClasses();

        result.Should().NotBeNull();
        result.Count.Should().Be(2);
        result[0].Name.Should().Be("TestClass1");
        result[1].Name.Should().Be("TestClass2");
        result[0].Id.Should().NotBeEmpty();
        result[1].Id.Should().NotBeEmpty();
    }
    #endregion

    #region Update
    [TestMethod]
    public void UpdateClassEntityShouldUpdateSuccessfully()
    {
        var classEntityName = "NewClassName";
        var requestDto = new CreateClassEntityRequestDto
        {
            Name = "OldClassName",
            Inheritance = "Concrete",
            BaseClassName = "Object"
        };

        var args = requestDto.Args();

        _classEntityLogicMock
            .Setup(logic => logic.Update(args, classEntityName))
            .Verifiable();

        _classEntityController.Update(classEntityName, requestDto);

        _classEntityLogicMock.Verify(logic => logic.Update(args, classEntityName), Times.Once);
    }
    #endregion

    #region InheritInterface
    [TestMethod]
    public void InheritInterfaceShouldCallLogicWithCorrectArgs()
    {
        var classEntityId = Guid.NewGuid().ToString();
        var request = new InheritInterfaceRequestDto
        {
            InterfaceName = "TestInterface"
        };

        var args = request.Args();

        _classEntityLogicMock
            .Setup(logic => logic.InheritInterface(classEntityId, args))
            .Verifiable();

        _classEntityController.InheritInterface(classEntityId, request);

        _classEntityLogicMock.Verify(logic => logic.InheritInterface(classEntityId, args), Times.Once);
    }
    #endregion

    #region GetClassById

    [TestMethod]
    public void GetClassByIdShouldReturnOkClass()
    {
        var classEntityId = Guid.NewGuid();

        var classEntity = new ClassEntity
        {
            Id = classEntityId,
            Name = "TestClass",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object,
            BaseNamespace = PredefinedNamespaceEntities.System
        };

        _classEntityLogicMock
            .Setup(r => r.GetClassByIdWithBaseClassAndBaseNamespace(classEntityId.ToString()))
            .Returns(classEntity);

        var result = _classEntityController.GetClassById(classEntityId.ToString());

        result.Should().NotBeNull();
        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id.ToString());
        result.Name.Should().Be(classEntity.Name);
        result.Inheritance.Should().Be(classEntity.Inheritance.ToString());
        result.BaseClassName.Should().Be(classEntity.BaseClass.Name);
        result.BaseNamespaceName.Should().Be(classEntity.BaseNamespace.Name);
    }
    #endregion
}
