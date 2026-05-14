using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using CodeSimulator.BusinessLogic.Parameter.Validator;
using CodeSimulator.Repository.Abstractions;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Parameter;

[TestClass]
public sealed class ParameterEntityTest
{
    private Mock<IRepository<ParameterEntity>> _parameterRepositoryMock = null;
    private Mock<IDataTypeEntityLogic> _dataTypeLogicMock = null;
    private Mock<IParameterEntityValidator> _parameterEntityValidatorMock = null;
    private Mock<IMethodSignatureEntityLogic> _methodSignatureLogicMock = null;
    private ParameterEntityLogic _service = null;

    [TestInitialize]
    public void Initialize()
    {
        _parameterRepositoryMock = new Mock<IRepository<ParameterEntity>>(MockBehavior.Strict);
        _dataTypeLogicMock = new Mock<IDataTypeEntityLogic>(MockBehavior.Strict);
        _parameterEntityValidatorMock = new Mock<IParameterEntityValidator>(MockBehavior.Strict);
        _methodSignatureLogicMock = new Mock<IMethodSignatureEntityLogic>(MockBehavior.Strict);
        _service = new ParameterEntityLogic(
            _methodSignatureLogicMock.Object,
            _dataTypeLogicMock.Object,
            _parameterEntityValidatorMock.Object,
            _parameterRepositoryMock.Object);
    }

    #region Success
    [TestMethod]
    public void CreateParameterSuccess()
    {
        var args = new CreateParameterEntityArgs("testVar", "int");

        var methodSignatureId = Guid.NewGuid();

        var methodSignatureToAddParameter = new MethodSignatureEntity
        {
            Id = methodSignatureId,
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [],
        };

        var methodToAddParameter = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodSignatureToAddParameter,
            MethodSignatureId = methodSignatureToAddParameter.Id,
            ClassAssociatedId = Guid.NewGuid(),
            ClassAssociated = PredefinedClassEntities.Object,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        methodSignatureToAddParameter.MethodImplementationId = methodToAddParameter.Id;
        methodSignatureToAddParameter.MethodImplementation = methodToAddParameter;

        var expectedDataType = PredefinedPrimitiveTypeEntities.Int;

        _methodSignatureLogicMock
            .Setup(x => x.GetMethodSignatureByIdWithParameters(
                It.Is<Guid>(g => g == methodSignatureId)))
            .Returns(methodSignatureToAddParameter);

        _parameterEntityValidatorMock
            .Setup(x => x.CreateParameterValidations(It.IsAny<ParameterEntity>(), It.IsAny<MethodSignatureEntity>()));

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName(It.Is<string>(s =>
                s.Equals("int", StringComparison.OrdinalIgnoreCase))))
            .Returns(expectedDataType);

        _parameterRepositoryMock
            .Setup(x => x.Create(It.Is<ParameterEntity>(l =>
                l.Name == args.Name &&
                l.DataType == expectedDataType &&
                l.DataTypeId == expectedDataType.Id &&
                l.MethodSignatureAssociatedId == methodSignatureToAddParameter.Id &&
                l.MethodSignatureAssociated == methodSignatureToAddParameter)));

        _parameterRepositoryMock
            .Setup(x => x.SaveChanges());

        var result = _service.Create(args, methodSignatureId.ToString());

        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().Be(args.Name);
        result.DataTypeId.Should().Be(expectedDataType.Id);
        result.DataType.Should().Be(expectedDataType);
        result.MethodSignatureAssociatedId.Should().Be(methodSignatureToAddParameter.Id);
        result.MethodSignatureAssociated.Should().Be(methodSignatureToAddParameter);
    }
    #endregion

    #region Failure
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateParameterWithNullOrEmptyName(string name)
    {
        var args = new CreateParameterEntityArgs(name, "int");
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddLocalVariable.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateParameterWithNameWithSpaceFailure()
    {
        var args = new CreateParameterEntityArgs("test var", "int");
        var methodToAddParameter = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddParameter.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateParameterWithNameStartingWithUpperCaseFailure()
    {
        var args = new CreateParameterEntityArgs("TestVar", "int");
        var methodToAddParameter = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddParameter.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateParameterWithNameLongerThan50CharactersFailure()
    {
        var args = new CreateParameterEntityArgs("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzzzz", "int");
        var methodToAddParameter = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddParameter.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateParameterWithNameIncludingSpecialCharactersFailure()
    {
        var args = new CreateParameterEntityArgs("name@", "int");
        var methodToAddParameter = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddParameter.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateParameterWithNameWithReservedWordsFailure()
    {
        var args = new CreateParameterEntityArgs("class", "int");
        var methodToAddParameter = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddParameter.Id.ToString());
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateParameterWithNullOrEmptyTypeName(string typeName)
    {
        var args = new CreateParameterEntityArgs("name", typeName);
        var methodToAddParameter = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddParameter.Id.ToString());
    }
    #endregion
}
