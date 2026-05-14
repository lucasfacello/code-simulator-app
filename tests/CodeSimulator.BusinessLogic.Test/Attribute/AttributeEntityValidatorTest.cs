using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Attribute.Validator;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Attribute;

[TestClass]
public sealed class AttributeEntityValidatorTest
{
    private Mock<IAttributeEntityRepository> _attributeEntityRepositoryMock = null!;
    private Mock<IClassEntityRepository> _classEntityRepositoryMock = null!;
    private AttributeEntityValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _attributeEntityRepositoryMock = new Mock<IAttributeEntityRepository>(MockBehavior.Strict);
        _classEntityRepositoryMock = new Mock<IClassEntityRepository>(MockBehavior.Strict);
        _validator = new AttributeEntityValidator(
            _attributeEntityRepositoryMock.Object,
            _classEntityRepositoryMock.Object);
    }

    #region CreateValidator
    #region Success
    [TestMethod]
    public void CreateValidatorSuccess()
    {
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "DataTypeName",
            "public",
            "Instance");

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName"
        };

        _classEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<ClassEntity, bool>>(
                predicate => predicate(new ClassEntity { Name = "ClassName" }))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName(classEntity.Name))
            .Returns(classEntity);
        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("DataTypeName"))
            .Returns(classEntity);

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<AttributeEntity, bool>>(predicate =>
                    predicate(new AttributeEntity
                    {
                        Name = args.Name,
                        ClassAssociatedId = classEntity.Id
                    }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(classEntity))))
            .Returns(true);

        _validator.CreateValidator(args, classEntity.Id.ToString());
    }

    [TestMethod]
    public void CreateValidatorWithValidInstantiatedTypeShouldPass()
    {
        var classId = Guid.NewGuid();
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "Animal",
            "public",
            "Instance",
            "Perro");

        var referenceType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Animal",
            BaseClass = null
        };

        var midType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Mamifero",
            BaseClass = referenceType
        };

        var instanceType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Perro",
            BaseClass = midType
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "MyClass"
        };

        _classEntityRepositoryMock
            .Setup(x => x.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Animal"))
            .Returns(referenceType);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Perro"))
            .Returns(instanceType);

        _classEntityRepositoryMock
            .Setup(x => x.GetById(classId))
            .Returns(classEntity);

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.IsAny<Func<AttributeEntity, bool>>()))
            .Returns(false);

        _validator.CreateValidator(args, classId.ToString());
    }

    [TestMethod]
    public void CreateValidatorShouldPassWhenScopeIsInstance()
    {
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "Int",
            "public",
            "Instance");

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "MyClass"
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);
        _attributeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<AttributeEntity, bool>>()))
            .Returns(false);
        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("MyClass"))
            .Returns(classEntity);
        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _validator.CreateValidator(args, classEntity.Id.ToString());
    }

    [TestMethod]
    public void CreateValidatorShouldPassWhenStaticAndNoInstanceAttributeInBase()
    {
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "Int",
            "public",
            "Static");

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Base",
            BaseClassId = PredefinedClassEntities.Object.Id,
            Attributes = []
        };
        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Derived",
            BaseClassId = baseClass.Id,
            Attributes = []
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);
        _attributeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<AttributeEntity, bool>>()))
            .Returns(false);
        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("Derived"))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(r => r.GetById(derivedClass.Id))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(r => r.GetAllClassesWithAllAttributes())
            .Returns([baseClass, derivedClass]);

        _validator.CreateValidator(args, derivedClass.Id.ToString());
    }

    [TestMethod]
    public void CreateValidatorShouldPassWhenStaticAndBaseAttributeIsStatic()
    {
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "Int",
            "public",
            "Static");

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Base",
            BaseClassId = PredefinedClassEntities.Object.Id,
            Attributes =
            [
                new AttributeEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "AttributeName",
                    Scope = MemberScope.Static,
                    ClassAssociatedId = Guid.Empty
                }

            ]
        };
        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Derived",
            BaseClassId = baseClass.Id,
            Attributes = []
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);
        _attributeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<AttributeEntity, bool>>()))
            .Returns(false);
        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("Derived"))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(r => r.GetById(derivedClass.Id))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(r => r.GetAllClassesWithAllAttributes())
            .Returns([baseClass, derivedClass]);

        _validator.CreateValidator(args, derivedClass.Id.ToString());
    }

    [TestMethod]
    public void CreateValidatorShouldPassWhenStaticAndNoBaseClassFound()
    {
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "DataTypeName",
            "public",
            "Static");

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Orphan",
            BaseClassId = Guid.NewGuid(),
            Attributes = []
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);
        _attributeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<AttributeEntity, bool>>()))
            .Returns(false);
        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("Orphan"))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("DataTypeName"))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(r => r.GetById(derivedClass.Id))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(r => r.GetAllClassesWithAllAttributes())
            .Returns([derivedClass]);

        _validator.CreateValidator(args, derivedClass.Id.ToString());
    }

    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void CreateValidatorClassDoesNotExist()
    {
        var classId = Guid.NewGuid();

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "ClassName"
        };

        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "DataTypeName",
            "public",
            "Instance");

        _classEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p(classEntity))))
            .Returns(false);

        _validator.CreateValidator(args, classId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateValidatorClassIsPredefined()
    {
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "DataTypeName",
            "public",
            "Instance");

        var classEntity = PredefinedClassEntities.Object;

        _classEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<ClassEntity, bool>>(
                predicate => predicate(classEntity))))
            .Returns(true);

        _validator.CreateValidator(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(EntityAlreadyExistsException))]
    public void CreateValidatorAttributeAlreadyExists()
    {
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "DataTypeName",
            "public",
            "Instance");

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName"
        };

        _classEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<ClassEntity, bool>>(
                predicate => predicate(new ClassEntity { Name = "ClassName" }))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName(classEntity.Name))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("DataTypeName"))
            .Returns(classEntity);

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.IsAny<Func<AttributeEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(classEntity))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _validator.CreateValidator(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateValidatorShouldThrowWhenStaticHidesInstanceAttributeInBase()
    {
        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "Int",
            "public",
            "Static");

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Base",
            BaseClassId = PredefinedClassEntities.Object.Id,
            Attributes =
            [
                new AttributeEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "AttributeName",
                    Scope = MemberScope.Instance,
                    ClassAssociatedId = Guid.Empty
                }

            ]
        };
        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Derived",
            BaseClassId = baseClass.Id,
            Attributes = []
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);
        _attributeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<AttributeEntity, bool>>()))
            .Returns(false);
        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("Derived"))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(r => r.GetById(derivedClass.Id))
            .Returns(derivedClass);
        _classEntityRepositoryMock
            .Setup(r => r.GetAllClassesWithAllAttributes())
            .Returns([baseClass, derivedClass]);
        _classEntityRepositoryMock
            .Setup(r => r.GetById(derivedClass.Id))
            .Returns(derivedClass);

        _validator.CreateValidator(args, derivedClass.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateValidatorShouldThrowWhenInstantiatedTypeIsNotSubclass()
    {
        var classId = Guid.NewGuid();

        var args = new CreateAttributeEntityArgs(
            "AttributeName",
            "Animal",
            "public",
            "Instance",
            "Vehiculo");

        var referenceType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Animal"
        };

        var invalidInstanceType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Vehiculo",
            BaseClass = null // No relación con Animal
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "MyClass"
        };

        _classEntityRepositoryMock
            .Setup(x => x.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Animal"))
            .Returns(referenceType);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Vehiculo"))
            .Returns(invalidInstanceType);

        _classEntityRepositoryMock
            .Setup(x => x.GetById(classId))
            .Returns(classEntity);

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.IsAny<Func<AttributeEntity, bool>>()))
            .Returns(false);

        _validator.CreateValidator(args, classId.ToString());
    }

    #endregion
    #endregion

    #region UpdateValidator
    #region Success
    [TestMethod]
    public void UpdateValidatorSuccess()
    {
        var attributeId = Guid.NewGuid();
        var classId = Guid.NewGuid();

        var args = new CreateAttributeEntityArgs(
            "NewName",
            "Int",
            "Public",
            "Instance");

        var existingAttribute = new AttributeEntity
        {
            Id = attributeId,
            Name = "OldName",
            ClassAssociatedId = classId,
            ClassAssociated = PredefinedClassEntities.Object,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            Access = Accessibility.Public,
            Scope = MemberScope.Instance
        };

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<AttributeEntity, bool>>(predicate =>
                    predicate(existingAttribute))))
            .Returns(true);

        _attributeEntityRepositoryMock
            .Setup(x => x.GetAttributeByIdWithDataType(attributeId))
            .Returns(existingAttribute);

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<AttributeEntity, bool>>(predicate =>
                    predicate(new AttributeEntity
                    {
                        Id = Guid.NewGuid(),
                        Name = args.Name,
                        ClassAssociatedId = classId
                    }))))
            .Returns(false);

        _validator.UpdateValidator(args, attributeId.ToString());
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void UpdateAttributeFailsWhenAttributeDoesNotExist()
    {
        var attributeId = Guid.NewGuid().ToString();

        var args = new CreateAttributeEntityArgs(
            "NewName",
            "Int",
            "Public",
            "Instance");

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<AttributeEntity, bool>>(f =>
                f(new AttributeEntity { Id = Guid.Parse(attributeId) }))))
            .Returns(false);

        _validator.UpdateValidator(args, attributeId);
    }

    [TestMethod]
    [ExpectedException(typeof(EntityAlreadyExistsException))]
    public void UpdateAttributeFailsWhenNameAlreadyExistsInSameClass()
    {
        var existingId = Guid.NewGuid();
        var classId = Guid.NewGuid();

        var attributeExisting = new AttributeEntity
        {
            Id = existingId,
            Name = "OldName",
            Access = Accessibility.Public,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ClassAssociatedId = classId,
            ClassAssociated = PredefinedClassEntities.Object
        };

        var args = new CreateAttributeEntityArgs(
            "NewName", "Int", "Public", "Instance");

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<AttributeEntity, bool>>(f =>
                f(attributeExisting))))
            .Returns(true);

        _attributeEntityRepositoryMock
            .Setup(x => x.GetAttributeByIdWithDataType(existingId))
            .Returns(attributeExisting);

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<AttributeEntity, bool>>(f =>
                f(new AttributeEntity
                {
                    Id = Guid.NewGuid(),
                    Name = args.Name,
                    ClassAssociatedId = classId
                }))))
            .Returns(true);

        _validator.UpdateValidator(args, existingId.ToString());
    }
    #endregion
    #endregion

    #region DeleteValidator
    #region Success
    [TestMethod]
    public void DeleteValidatorSuccess()
    {
        var attributeId = Guid.NewGuid().ToString();

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<AttributeEntity, bool>>(f =>
                f(new AttributeEntity { Id = Guid.Parse(attributeId) }))))
            .Returns(true);

        _validator.DeleteValidator(attributeId);
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void DeleteValidatorAttributeDoesNotExist()
    {
        var attributeId = Guid.NewGuid().ToString();

        _attributeEntityRepositoryMock
            .Setup(x => x.Exists(It.Is<Func<AttributeEntity, bool>>(f =>
                f(new AttributeEntity { Id = Guid.Parse(attributeId) }))))
            .Returns(false);

        _validator.DeleteValidator(attributeId);
    }
    #endregion
    #endregion
}
