using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.LocalVariable;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.LocalVariable.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.Repository.Abstractions;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.LocalVariable;

[TestClass]
public sealed class LocalVariableEntityTest
{
    private Mock<IRepository<LocalVariableEntity>> _localVariableLogicMock = null;
    private Mock<IDataTypeEntityLogic> _dataTypeLogicMock = null;
    private Mock<IMethodImplementationEntityLogic> _methodLogicMock = null;
    private Mock<ILocalVariableEntityValidator> _localVariableEntityValidatorMock = null;
    private LocalVariableEntityLogic _service = null!;

    [TestInitialize]
    public void Initialize()
    {
        _localVariableLogicMock = new Mock<IRepository<LocalVariableEntity>>();
        _dataTypeLogicMock = new Mock<IDataTypeEntityLogic>();
        _methodLogicMock = new Mock<IMethodImplementationEntityLogic>();
        _localVariableEntityValidatorMock = new Mock<ILocalVariableEntityValidator>();
        _service = new LocalVariableEntityLogic(_methodLogicMock.Object,
            _dataTypeLogicMock.Object,
            _localVariableEntityValidatorMock.Object,
            _localVariableLogicMock.Object);
    }

    #region Success

    [TestMethod]
    public void CreateLocalVariableSuccess()
    {
        var args = new CreateLocalVariableEntityArgs("testVar", "int");
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid(),
            ClassAssociated = PredefinedClassEntities.Object,
            InheritanceType = MethodInheritanceType.Abstract,
            Access = Accessibility.Public
        };

        var expectedDataType = PredefinedPrimitiveTypeEntities.Int;
        var methodId = methodToAddLocalVariable.Id.ToString();

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName(It.Is<string>(s =>
                s.Equals("int", StringComparison.OrdinalIgnoreCase))))
            .Returns(expectedDataType);

        _methodLogicMock
            .Setup(x => x.GetMethodById(It.Is<string>(id => id == methodId)))
            .Returns(methodToAddLocalVariable);

        _localVariableLogicMock
            .Setup(x => x.Create(It.Is<LocalVariableEntity>(l =>
                l.Name == args.Name &&
                l.DataTypeId == expectedDataType.Id &&
                l.DataType == expectedDataType &&
                l.MethodImplementationId == methodToAddLocalVariable.Id &&
                l.MethodImplementationAssociated == methodToAddLocalVariable)));

        var result = _service.Create(args, methodId);

        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().Be(args.Name);
        result.DataTypeId.Should().Be(expectedDataType.Id);
        result.DataType.Should().Be(expectedDataType);
        result.MethodImplementationId.Should().Be(methodToAddLocalVariable.Id);
        result.MethodImplementationAssociated.Should().Be(methodToAddLocalVariable);
    }

    [TestMethod]
    public void CreateLocalVariableWithInstantiatedTypeShouldCreateSuccessfully()
    {
        // Arrange
        var args = new CreateLocalVariableEntityArgs("testVar", "Animal", "Perro");

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid(),
            ClassAssociated = PredefinedClassEntities.Object,
            InheritanceType = MethodInheritanceType.Abstract,
            Access = Accessibility.Public
        };
        var methodId = method.Id.ToString();

        var declaredType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Animal",
            BaseClass = PredefinedClassEntities.Object,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var instantiatedType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Perro",
            BaseClass = declaredType,
            BaseClassId = declaredType.Id
        };

        _methodLogicMock
            .Setup(x => x.GetMethodById(methodId))
            .Returns(method);

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName("Animal"))
            .Returns(declaredType);

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName("Perro"))
            .Returns(instantiatedType);

        _localVariableEntityValidatorMock
            .Setup(v => v.CreateLocalVariableValidations(args, method));

        _localVariableLogicMock
            .Setup(r => r.Create(It.Is<LocalVariableEntity>(lv =>
                lv.Name == args.Name &&
                lv.DataTypeId == declaredType.Id &&
                lv.DataType == declaredType &&
                lv.MethodImplementationId == method.Id &&
                lv.MethodImplementationAssociated == method &&
                lv.InstantiatedType == instantiatedType)));

        // Act
        var result = _service.Create(args, methodId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().Be(args.Name);
        result.DataTypeId.Should().Be(declaredType.Id);
        result.DataType.Should().Be(declaredType);
        result.MethodImplementationId.Should().Be(method.Id);
        result.MethodImplementationAssociated.Should().Be(method);
        result.InstantiatedType.Should().Be(instantiatedType);
    }

    #endregion

    #region Failure
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateLocalVariableWithNullOrEmptyName(string name)
    {
        var args = new CreateLocalVariableEntityArgs(name, "int");
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddLocalVariable.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateLocalVariableWithNameWithSpaceFailure()
    {
        var args = new CreateLocalVariableEntityArgs("test var", "int");
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddLocalVariable.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateLocalVariableWithNameStartingWithUpperCaseFailure()
    {
        var args = new CreateLocalVariableEntityArgs("TestVar", "int");
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddLocalVariable.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateLocalVariableWithNameLongerThan50CharactersFailure()
    {
        var args = new CreateLocalVariableEntityArgs("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzzzz", "int");
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddLocalVariable.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateLocalVariableWithNameIncludingSpecialCharactersFailure()
    {
        var args = new CreateLocalVariableEntityArgs("name@", "int");
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddLocalVariable.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateLocalVariableWithNameWithReservedWordsFailure()
    {
        var args = new CreateLocalVariableEntityArgs("class", "int");
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddLocalVariable.Id.ToString());
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateLocalVariableWithNullOrEmptyTypeName(string typeName)
    {
        var args = new CreateLocalVariableEntityArgs("name", typeName);
        var methodToAddLocalVariable = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = Guid.NewGuid()
        };

        _service.Create(args, methodToAddLocalVariable.Id.ToString());
    }

    #endregion
}
