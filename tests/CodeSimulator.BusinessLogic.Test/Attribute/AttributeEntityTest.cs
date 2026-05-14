using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Attribute.Validator;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Attribute;

[TestClass]
public sealed class AttributeEntityTest
{
    private Mock<IAttributeEntityRepository> _attributeRepositoryMock = null;
    private Mock<IDataTypeEntityLogic> _dataTypeLogicMock = null;
    private Mock<IClassEntityLogic> _classLogicMock = null;
    private Mock<IAttributeEntityValidator> _attributeEntityValidatorMock = null;
    private AttributeEntityLogic _service = null;

    [TestInitialize]
    public void Initialize()
    {
        _attributeRepositoryMock = new Mock<IAttributeEntityRepository>(MockBehavior.Strict);
        _dataTypeLogicMock = new Mock<IDataTypeEntityLogic>(MockBehavior.Strict);
        _classLogicMock = new Mock<IClassEntityLogic>(MockBehavior.Strict);
        _attributeEntityValidatorMock = new Mock<IAttributeEntityValidator>(MockBehavior.Strict);
        _service = new AttributeEntityLogic(
            _attributeRepositoryMock.Object,
            _dataTypeLogicMock.Object,
            _classLogicMock.Object,
            _attributeEntityValidatorMock.Object);
    }

    #region Success
    [TestMethod]
    public void CreateAttributeSuccess()
    {
        var args = new CreateAttributeEntityArgs("Name", "Int", "Public", "Instance");

        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var expectedDataType = PredefinedPrimitiveTypeEntities.Int;

        _attributeEntityValidatorMock
            .Setup(x => x.CreateValidator(args, classToAddAttribute.Id.ToString()));

        _classLogicMock
            .Setup(x => x.GetClassById(classToAddAttribute.Id.ToString()))
            .Returns(classToAddAttribute);

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName(It.Is<string>(s =>
                s.Equals(args.DataTypeName, StringComparison.OrdinalIgnoreCase))))
            .Returns(expectedDataType);

        _attributeRepositoryMock
            .Setup(x => x.Create(It.Is<AttributeEntity>(a =>
                a.Name == args.Name &&
                a.DataTypeId == expectedDataType.Id &&
                a.DataType == expectedDataType &&
                a.ClassAssociatedId == classToAddAttribute.Id &&
                a.ClassAssociated == classToAddAttribute &&
                a.Access == args.Access &&
                a.Scope == args.Scope)));

        _attributeRepositoryMock
            .Setup(x => x.SaveChanges());

        var result = _service.Create(args, classToAddAttribute.Id.ToString());

        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().Be(args.Name);
        result.DataType.Should().Be(expectedDataType);
        result.DataTypeId.Should().Be(expectedDataType.Id);
        result.Access.Should().Be(args.Access);
        result.Scope.Should().Be(args.Scope);
        result.ClassAssociatedId.Should().Be(classToAddAttribute.Id);
        result.ClassAssociated.Should().Be(classToAddAttribute);
        result.InstantiatedType.Should().Be(expectedDataType);
    }

    [TestMethod]
    public void CreateAttributeWithInstanceTypeSuccess()
    {
        // Arrange
        var args = new CreateAttributeEntityArgs("Nombre", "Animal", "Public", "Instance", "Perro");

        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClaseAnimal",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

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

        _attributeEntityValidatorMock
            .Setup(x => x.CreateValidator(args, classToAddAttribute.Id.ToString()));

        _classLogicMock
            .Setup(x => x.GetClassById(classToAddAttribute.Id.ToString()))
            .Returns(classToAddAttribute);

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName("Animal"))
            .Returns(declaredType);

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName("Perro"))
            .Returns(instantiatedType);

        _attributeRepositoryMock
            .Setup(x => x.Create(It.Is<AttributeEntity>(a =>
                a.Name == args.Name &&
                a.DataTypeId == declaredType.Id &&
                a.DataType == declaredType &&
                a.ClassAssociatedId == classToAddAttribute.Id &&
                a.ClassAssociated == classToAddAttribute &&
                a.Access == args.Access &&
                a.Scope == args.Scope &&
                a.InstantiatedType == instantiatedType)));

        _attributeRepositoryMock
            .Setup(x => x.SaveChanges());

        // Act
        var result = _service.Create(args, classToAddAttribute.Id.ToString());

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(args.Name);
        result.DataTypeId.Should().Be(declaredType.Id);
        result.DataType.Should().Be(declaredType);
        result.Access.Should().Be(args.Access);
        result.Scope.Should().Be(args.Scope);
        result.ClassAssociatedId.Should().Be(classToAddAttribute.Id);
        result.ClassAssociated.Should().Be(classToAddAttribute);
        result.InstantiatedType.Should().Be(instantiatedType);
    }
    #endregion

    #region Failure
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateAttributeWithEmptyOrNullNameFailure(string name)
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
        name,
        "Int",
        "Public",
        "Instance");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateAttributeWithDatatypeOrNullNameFailure(string datatype)
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
            "Name",
            datatype,
            "Public",
            "Instance");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateAttributeWithNameWithSpaceFailure()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
        "A name with space",
        "Int",
        "Public",
        "Instance");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateAttributeWithNameStartingWithLowerCaseFailure()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
            "aName",
            "Int",
            "Public",
            "Instance");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateAttributeWithNameLongerThan50CharactersFailure()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
            "ThisNameIsLongerThan50CharactersAndShouldThrowAnException",
            "Int",
            "Public",
            "Instance");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateAttributeWithNameIncludingSpecialCharactersFailure()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
            "Name@",
            "Int",
            "Public",
            "Instance");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateAttributeWithNameWithReservedWordsFailure()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
            "Public",
            "Int",
            "Public",
            "Instance");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CreateAttributeWithInvalidAccessFailure()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
            "Name",
            "Int",
            "InvalidAccess",
            "Instance");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CreateAttributeWithInvalidScopeFailure()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
            "Name",
            "Int",
            "public",
            "InvalidScope");

        _service.Create(args, classToAddAttribute.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CreateAttributeWithInvalidDataTypeFailure()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var args = new CreateAttributeEntityArgs(
            "Name",
            "InvalidDataType",
            "Public",
            "Instance");

        _attributeEntityValidatorMock
            .Setup(x => x.CreateValidator(args, classToAddAttribute.Id.ToString()));

        _classLogicMock
            .Setup(x => x.GetClassById(It.IsAny<string>()))
            .Returns(classToAddAttribute);

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName(It.IsAny<string>()))
            .Throws(new ArgumentOutOfRangeException());

        _service.Create(args, classToAddAttribute.Id.ToString());
    }
    #endregion

    #region Methods
    #region Update
    [TestMethod]
    public void UpdateAttributeSuccess()
    {
        var classId = Guid.NewGuid();

        var attributeExisting = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "OldName",
            Access = Accessibility.Public,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ClassAssociatedId = classId,
            ClassAssociated = PredefinedClassEntities.Object
        };

        var args = new CreateAttributeEntityArgs("NewName", "Int", "Public", "Instance");
        var expectedDataType = PredefinedPrimitiveTypeEntities.Int;

        _attributeEntityValidatorMock
            .Setup(x => x.UpdateValidator(args, attributeExisting.Id.ToString()));

        _attributeRepositoryMock
            .Setup(x => x.GetById(attributeExisting.Id))
            .Returns(attributeExisting);

        _dataTypeLogicMock
            .Setup(x => x.GetDataTypeByName(It.Is<string>(s =>
                s.Equals(args.DataTypeName, StringComparison.OrdinalIgnoreCase))))
            .Returns(expectedDataType);

        _attributeRepositoryMock
            .Setup(x => x.Update(It.Is<AttributeEntity>(a =>
                a.Id == attributeExisting.Id &&
                a.Name == args.Name &&
                a.DataTypeId == expectedDataType.Id &&
                a.DataType == expectedDataType &&
                a.Access == args.Access)));

        _attributeRepositoryMock
            .Setup(x => x.SaveChanges());

        _service.Update(args, attributeExisting.Id.ToString());

        attributeExisting.Should().NotBeNull();
        attributeExisting.Id.Should().Be(attributeExisting.Id);
        attributeExisting.Name.Should().Be(args.Name);
        attributeExisting.DataTypeId.Should().Be(expectedDataType.Id);
        attributeExisting.DataType.Should().Be(expectedDataType);
        attributeExisting.Access.Should().Be(args.Access);
    }
    #endregion

    #region Delete
    [TestMethod]
    public void DeleteWithValidAttributeEntityShouldDelete()
    {
        var attributeExisting = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "OldName",
            Access = Accessibility.Public,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ClassAssociatedId = Guid.NewGuid(),
            ClassAssociated = PredefinedClassEntities.Object
        };

        _attributeEntityValidatorMock
            .Setup(x => x.DeleteValidator(attributeExisting.Id.ToString()));

        _attributeRepositoryMock
            .Setup(x => x.GetById(attributeExisting.Id))
            .Returns(attributeExisting);

        _attributeRepositoryMock
            .Setup(x => x.Delete(attributeExisting));

        _attributeRepositoryMock
            .Setup(x => x.SaveChanges());

        _service.Delete(attributeExisting.Id.ToString());

        _attributeRepositoryMock.Verify(x => x.Delete(attributeExisting), Times.Once);
    }
    #endregion

    #region GetById
    [TestMethod]
    public void GetByIdWithValidAttributeIdShouldReturnAttributeEntity()
    {
        var attributeId = Guid.NewGuid();
        var expectedAttribute = new AttributeEntity
        {
            Id = attributeId,
            Name = "TestAttribute",
            Access = Accessibility.Public,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ClassAssociatedId = Guid.NewGuid(),
            ClassAssociated = PredefinedClassEntities.Object
        };

        _attributeRepositoryMock
            .Setup(x => x.GetAttributeByIdWithDataType(attributeId))
            .Returns(expectedAttribute);

        var result = _service.GetById(attributeId.ToString());

        result.Should().NotBeNull();
        result.Id.Should().Be(expectedAttribute.Id);
        result.Name.Should().Be(expectedAttribute.Name);
        result.DataType.Should().Be(expectedAttribute.DataType);
        result.DataTypeId.Should().Be(expectedAttribute.DataTypeId);
        result.Access.Should().Be(expectedAttribute.Access);
    }
    #endregion

    #region GetAllAttributes
    [TestMethod]
    public void GetAllAttributesWithValidClassIdShouldReturnListOfAttributes()
    {
        var classId = Guid.NewGuid();
        var expectedAttributes = new List<AttributeEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Attribute1",
                Access = Accessibility.Public,
                DataType = PredefinedPrimitiveTypeEntities.Int,
                DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
                ClassAssociatedId = classId,
                ClassAssociated = PredefinedClassEntities.Object
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Attribute2",
                Access = Accessibility.Private,
                DataType = PredefinedPrimitiveTypeEntities.Int,
                DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
                ClassAssociatedId = classId,
                ClassAssociated = PredefinedClassEntities.Object
            }
        };

        _classLogicMock
            .Setup(x => x.GetAllAttributes(classId.ToString()))
            .Returns(expectedAttributes);

        var result = _service.GetAllAttributes(classId.ToString());

        result.Should().NotBeNull();
        result.Should().HaveCount(expectedAttributes.Count);
        result.Should().BeEquivalentTo(expectedAttributes);
    }

    #endregion
    #endregion
}
