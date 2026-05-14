using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using CodeSimulator.BusinessLogic.Validators;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.MethodSignature;

[TestClass]
public sealed class MethodSignatureEntityTest
{
    private Mock<IMethodSignatureEntityRepository> _methodSignatureRepositoryMock = null;
    private Mock<IDataTypeEntityLogic> _dataTypeLogicMock = null;
    private Mock<IEntityValidators> _entityValidatorsMock = null;
    private MethodSignatureEntityLogic _service = null;

    [TestInitialize]
    public void Initialize()
    {
        _methodSignatureRepositoryMock = new Mock<IMethodSignatureEntityRepository>(MockBehavior.Strict);
        _dataTypeLogicMock = new Mock<IDataTypeEntityLogic>(MockBehavior.Strict);
        _entityValidatorsMock = new Mock<IEntityValidators>(MockBehavior.Strict);
        _service = new MethodSignatureEntityLogic(_methodSignatureRepositoryMock.Object,
            _dataTypeLogicMock.Object, _entityValidatorsMock.Object);
    }

    #region Create
    #region Success
    [TestMethod]
    public void CreateShouldCreateMethodSignatureEntity()
    {
        var args = new CreateMethodSignatureEntityArgs(
            "TestMethod", "int");

        var interfaceAssociatedId = Guid.NewGuid();
        var returnType = PredefinedPrimitiveTypeEntities.Int;

        var interfaceAssociated = new InterfaceEntity()
        {
            Id = interfaceAssociatedId,
            Name = "TestDataType"
        };

        _entityValidatorsMock
            .Setup(x => x.MethodSignature.CreateValidations(args, interfaceAssociatedId.ToString()));

        _dataTypeLogicMock.Setup(x => x.GetDataTypeByNameWithVoid("int"))
            .Returns(returnType);

        _methodSignatureRepositoryMock
            .Setup(x => x.Create(It.Is<MethodSignatureEntity>(a =>
                a.Name == args.Name &&
                a.ReturnTypeId == returnType.Id &&
                a.ReturnType == returnType &&
                a.InterfaceAssociatedId == interfaceAssociated.Id)));

        _methodSignatureRepositoryMock
            .Setup(x => x.SaveChanges());

        var resultId = _service.Create(args, interfaceAssociatedId.ToString());

        _methodSignatureRepositoryMock
            .Setup(x => x.GetById(resultId))
            .Returns(new MethodSignatureEntity
            {
                Id = resultId,
                Name = args.Name,
                ReturnTypeId = returnType.Id,
                ReturnType = returnType,
                InterfaceAssociatedId = interfaceAssociatedId,
                InterfaceAssociated = interfaceAssociated
            });

        var result = _service.GetMethodSignatureById(resultId);

        resultId.Should().NotBeEmpty();
        resultId.Should().NotBe(Guid.Empty);
        result.Should().NotBeNull();
        result.Name.Should().Be(args.Name);
        result.ReturnTypeId.Should().Be(returnType.Id);
        result.ReturnType.Should().Be(returnType);
        result.InterfaceAssociatedId.Should().Be(interfaceAssociatedId);
        result.InterfaceAssociated.Should().NotBeNull();
        _methodSignatureRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateWith1ParameterShouldCreateMethodSignatureEntity()
    {
        var args = new CreateMethodSignatureEntityArgs(
            "TestMethod", "int");

        var returnType = PredefinedPrimitiveTypeEntities.Int;

        _dataTypeLogicMock.Setup(x => x.GetDataTypeByNameWithVoid("int"))
            .Returns(returnType);

        _methodSignatureRepositoryMock
            .Setup(x => x.Create(It.Is<MethodSignatureEntity>(a =>
                a.Name == args.Name &&
                a.ReturnTypeId == returnType.Id &&
                a.ReturnType == returnType)));

        var result = _service.Create(args);

        result.Should().NotBeEmpty();
        result.Should().NotBe(Guid.Empty);
        _methodSignatureRepositoryMock.VerifyAll();
    }
    #endregion

    #region Failure
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateMethodSignatureWithEmptyOrNullNameFailure(string name)
    {
        var args = new CreateMethodSignatureEntityArgs(
            name,
            "Int");

        var interfaceToAddMethod = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InterfaceName"
        };

        _service.Create(args, interfaceToAddMethod.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateMethodSignatureWithNameContainingBlankSpacesFailure()
    {
        var args = new CreateMethodSignatureEntityArgs(
            "Test Method",
            "Int");

        var interfaceToAddMethod = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InterfaceName"
        };

        _service.Create(args, interfaceToAddMethod.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateMethodSignatureWithNameStartingWithLowercaseFailure()
    {
        var args = new CreateMethodSignatureEntityArgs(
            "testMethod",
            "Int");

        var interfaceToAddMethod = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InterfaceName"
        };

        _service.Create(args, interfaceToAddMethod.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateMethodSignatureWithNameLongerThan50CharsFailure()
    {
        var name = new string('A', 51);
        var args = new CreateMethodSignatureEntityArgs(
            name,
            "Int");

        var interfaceToAddMethod = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InterfaceName"
        };

        _service.Create(args, interfaceToAddMethod.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateMethodSignatureWithNameIncludingSpecialCharactersFailure()
    {
        var args = new CreateMethodSignatureEntityArgs(
            "Test@Method",
            "Int");

        var interfaceToAddMethod = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InterfaceName"
        };

        _service.Create(args, interfaceToAddMethod.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateMethodSignatureWithNameWithReservedWordsFailure()
    {
        var args = new CreateMethodSignatureEntityArgs(
            "Class",
            "Int");

        var interfaceToAddMethod = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InterfaceName"
        };

        _service.Create(args, interfaceToAddMethod.Name);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateMethodSignatureWithEmptyOrNullReturnTypeFailure(string returnType)
    {
        var args = new CreateMethodSignatureEntityArgs(
            "TestMethod",
            returnType);

        var interfaceToAddMethod = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InterfaceName"
        };

        _service.Create(args, interfaceToAddMethod.Name);
    }
    #endregion
    #endregion

    #region Delete
    #region Success
    [TestMethod]
    public void DeleteShouldRemoveMethodSignatureEntity()
    {
        var methodSignatureId = Guid.NewGuid();
        var methodSignature = new MethodSignatureEntity
        {
            Id = methodSignatureId,
            Name = "TestMethod",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ReturnType = PredefinedPrimitiveTypeEntities.Int,
            InterfaceAssociatedId = Guid.NewGuid(),
            InterfaceAssociated = new InterfaceEntity { Id = Guid.NewGuid(), Name = "ITestInterface" },
            MethodImplementationId = null,
            MethodImplementation = null
        };

        _entityValidatorsMock
            .Setup(x => x.MethodSignature.DeleteValidations(methodSignatureId.ToString()));

        _methodSignatureRepositoryMock
            .Setup(x => x.GetById(methodSignatureId))
            .Returns(methodSignature);

        _methodSignatureRepositoryMock
            .Setup(x => x.Delete(methodSignature));

        _methodSignatureRepositoryMock
            .Setup(x => x.SaveChanges());

        _service.Delete(methodSignatureId.ToString());

        _methodSignatureRepositoryMock.Verify(x => x.GetById(methodSignatureId), Times.Once);
        _methodSignatureRepositoryMock.Verify(x => x.Delete(methodSignature), Times.Once);
        _methodSignatureRepositoryMock.Verify(x => x.SaveChanges(), Times.Once);
        _entityValidatorsMock.Verify(x => x.MethodSignature.DeleteValidations(methodSignatureId.ToString()), Times.Once);
    }

    [TestMethod]
    public void DeleteShouldRemoveMethodSignatureWithImplementation()
    {
        var methodImplementationId = Guid.NewGuid();
        var methodSignatureId = Guid.NewGuid();
        var methodSignature = new MethodSignatureEntity
        {
            Id = methodSignatureId,
            Name = "TestMethod",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ReturnType = PredefinedPrimitiveTypeEntities.Int,
            MethodImplementationId = methodImplementationId,
            MethodImplementation = new MethodImplementationEntity { Id = methodImplementationId }
        };

        _entityValidatorsMock
            .Setup(x => x.MethodSignature.DeleteValidations(methodSignatureId.ToString()));

        _entityValidatorsMock
            .Setup(x => x.MethodImplementation.DeleteMethodValidations(methodImplementationId.ToString()));

        _methodSignatureRepositoryMock
            .Setup(x => x.GetById(methodSignatureId))
            .Returns(methodSignature);

        _methodSignatureRepositoryMock
            .Setup(x => x.Delete(methodSignature));

        _methodSignatureRepositoryMock
            .Setup(x => x.SaveChanges());

        _service.Delete(methodSignatureId.ToString());

        _methodSignatureRepositoryMock.Verify(x => x.GetById(methodSignatureId), Times.Once);
        _entityValidatorsMock.Verify(x => x.MethodSignature.DeleteValidations(methodSignatureId.ToString()), Times.Once);
        _entityValidatorsMock.Verify(x => x.MethodImplementation.DeleteMethodValidations(methodImplementationId.ToString()), Times.Once);
        _methodSignatureRepositoryMock.Verify(x => x.Delete(methodSignature), Times.Once);
        _methodSignatureRepositoryMock.Verify(x => x.SaveChanges(), Times.Once);
    }

    #endregion

    #region Failure
    #endregion
    #endregion

    #region GetMethodSignatureById
    [TestMethod]
    public void GetMethodSignatureByIdShouldReturnMethodSignatureEntity()
    {
        var methodSignatureId = Guid.NewGuid();
        var methodSignature = new MethodSignatureEntity
        {
            Id = methodSignatureId,
            Name = "TestMethod",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "param1",
                    DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
                    MethodSignatureAssociatedId = methodSignatureId
                }

            ]
        };

        _methodSignatureRepositoryMock
            .Setup(x => x.GetById(methodSignatureId))
            .Returns(methodSignature);

        var result = _service.GetMethodSignatureById(methodSignatureId);

        result.Should().NotBeNull();
        result.Id.Should().Be(methodSignatureId);
        result.Name.Should().Be("TestMethod");
        result.ReturnTypeId.Should().Be(PredefinedPrimitiveTypeEntities.Int.Id);
        result.InterfaceAssociatedId.Should().Be(methodSignature.InterfaceAssociatedId);
        result.Parameters.Should().HaveCount(1);
        _methodSignatureRepositoryMock.VerifyAll();
    }
    #endregion
}
