using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Validators;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Class;

[TestClass]
public sealed class ClassEntityTest
{
    private Mock<IClassEntityRepository> _classEntityRepositoryMock = null;
    private Mock<INamespaceEntityLogic> _namespaceEntityLogicMock = null;
    private Mock<IInterfaceEntityLogic> _interfaceEntityLogicMock = null;
    private Mock<IEntityValidators> _validatorMock = null;
    private ClassEntityLogic _service = null;

    [TestInitialize]
    public void Initialize()
    {
        _classEntityRepositoryMock = new Mock<IClassEntityRepository>(MockBehavior.Strict);
        _namespaceEntityLogicMock = new Mock<INamespaceEntityLogic>(MockBehavior.Strict);
        _interfaceEntityLogicMock = new Mock<IInterfaceEntityLogic>(MockBehavior.Strict);
        _validatorMock = new Mock<IEntityValidators>(MockBehavior.Strict);
        _service = new ClassEntityLogic(_classEntityRepositoryMock.Object,
            _namespaceEntityLogicMock.Object,
            _interfaceEntityLogicMock.Object,
            _validatorMock.Object);
    }

    #region Success
    [TestMethod]
    public void CreateClassSuccess()
    {
        var args = new CreateClassEntityArgs(
            "Name",
            "Concrete",
            "Object",
            "System");

        var expectedBaseClass = PredefinedClassEntities.Object;
        var expectedBaseNamespace = PredefinedNamespaceEntities.System;

        _validatorMock
            .Setup(v => v.Class.CreateValidations(args));

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Object"))
            .Returns(expectedBaseClass);

        _namespaceEntityLogicMock
            .Setup(n => n.GetNamespaceByName(args.BaseNamespaceName))
            .Returns(expectedBaseNamespace);

        _classEntityRepositoryMock
            .Setup(r => r.Create(It.Is<ClassEntity>(a =>
                a.Id != Guid.Empty &&
                a.Name == args.Name &&
                a.Inheritance == args.Inheritance &&
                a.BaseClass == expectedBaseClass)));

        _classEntityRepositoryMock
            .Setup(x => x.SaveChanges());

        var result = _service.Create(args);
        _service.SaveChanges();

        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Id.Should().NotBe(Guid.Empty);

        result.Name.Should().Be(args.Name);
        result.Inheritance.Should().Be(args.Inheritance);
        result.BaseClass.Should().Be(expectedBaseClass);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    public void CreateClassWithEmptyOrNullBaseClassCreatesClassWithObjectAsBaseClass(string baseClass)
    {
        var args = new CreateClassEntityArgs(
            "Name",
            "Concrete",
            baseClass,
            "System");

        _validatorMock
            .Setup(v => v.Class.CreateValidations(args));

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Object"))
            .Returns(PredefinedClassEntities.Object);

        _namespaceEntityLogicMock
            .Setup(n => n.GetNamespaceByName(args.BaseNamespaceName))
            .Returns(PredefinedNamespaceEntities.System);

        _classEntityRepositoryMock
            .Setup(r => r.Create(It.Is<ClassEntity>(a =>
                a.Id != Guid.Empty &&
                a.Name == args.Name &&
                a.Inheritance == args.Inheritance &&
                a.BaseClass == PredefinedClassEntities.Object)));

        _classEntityRepositoryMock
            .Setup(x => x.SaveChanges());

        var result = _service.Create(args);

        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().Be(args.Name);
        result.Inheritance.Should().Be(args.Inheritance);
        result.BaseClass.Should().Be(PredefinedClassEntities.Object);
        result.BaseClassId.Should().Be(PredefinedClassEntities.Object.Id);
        result.BaseNamespace.Should().Be(PredefinedNamespaceEntities.System);
        result.BaseNamespaceId.Should().Be(PredefinedNamespaceEntities.System.Id);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    public void CreateClassWithEmptyOrNullBaseNamespaceCreatesClassWithSystemAsBaseNamespace(
        string baseNamespace)
    {
        var args = new CreateClassEntityArgs(
            "Name",
            "Concrete",
            "Object",
            baseNamespace);

        _validatorMock
            .Setup(v => v.Class.CreateValidations(args));

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Object"))
            .Returns(PredefinedClassEntities.Object);

        _namespaceEntityLogicMock
            .Setup(n => n.GetNamespaceByName(args.BaseNamespaceName))
            .Returns(PredefinedNamespaceEntities.System);

        _classEntityRepositoryMock
            .Setup(r => r.Create(It.Is<ClassEntity>(a =>
                a.Id != Guid.Empty &&
                a.Name == args.Name &&
                a.Inheritance == args.Inheritance &&
                a.BaseClass == PredefinedClassEntities.Object &&
                a.BaseNamespace == PredefinedNamespaceEntities.System)));

        _classEntityRepositoryMock
            .Setup(x => x.SaveChanges());

        var result = _service.Create(args);

        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().Be(args.Name);
        result.Inheritance.Should().Be(args.Inheritance);
        result.BaseClass.Should().Be(PredefinedClassEntities.Object);
        result.BaseClassId.Should().Be(PredefinedClassEntities.Object.Id);
        result.BaseNamespace.Should().Be(PredefinedNamespaceEntities.System);
        result.BaseNamespaceId.Should().Be(PredefinedNamespaceEntities.System.Id);
    }
    #endregion

    #region Failure
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateClassWithEmptyOrNullNameFailure(string name)
    {
        var args = new CreateClassEntityArgs(
            name,
            "Concrete",
            "BaseClassName",
            "System");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClassWithNameWithSpaceFailure()
    {
        var args = new CreateClassEntityArgs(
            "A name with space",
            "Concrete",
            "BaseClassName",
            "System");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClassWithNameStartingWithLowerCaseFailure()
    {
        var args = new CreateClassEntityArgs(
            "aName",
            "Concrete",
            "BaseClassName",
            "System");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClassWithNameLongerThan50CharactersFailure()
    {
        var args = new CreateClassEntityArgs(
            "ThisIsANameThatIsLongerThanFiftyCharactersAndShouldFail",
            "Concrete",
            "BaseClassName",
            "System");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClassWithNameIncludingSpecialCharactersFailure()
    {
        var args = new CreateClassEntityArgs(
            "Name@",
            "Concrete",
            "BaseClassName",
            "System");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateClassWithNameWithReservedWordsFailure()
    {
        var args = new CreateClassEntityArgs(
            "Public",
            "Concrete",
            "BaseClassName",
            "System");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CreateClassWithInvalidInheritanceFailure()
    {
        var args = new CreateClassEntityArgs(
            "Name",
            "InvalidInheritance",
            "BaseClassName",
            "System");

        _service.Create(args);
    }
    #endregion

    #region Methods
    #region Delete
    [TestMethod]
    public void DeleteWithValidClassEntityShouldDelete()
    {
        const string className = "MyClass";
        var validClassEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = Guid.NewGuid(),
            BaseClass = new ClassEntity { Id = Guid.NewGuid(), Name = "BaseClass" }
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(validClassEntity.Id))
            .Returns(validClassEntity);

        _validatorMock
            .Setup(v => v.Class.DeleteValidations(validClassEntity.Id.ToString()));

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByNameWithAttributesAndMethods(className))
            .Returns(validClassEntity);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName(className))
            .Returns(validClassEntity);

        _classEntityRepositoryMock
            .Setup(x => x.Delete(validClassEntity));

        _classEntityRepositoryMock
            .Setup(x => x.SaveChanges());

        _service.Delete(validClassEntity.Id.ToString());
    }

    [TestMethod]
    public void DeleteWithMultipleAttributesAndMethodsShouldValidateAllAndDelete()
    {
        var className = "MyClass";

        var attribute1 = new AttributeEntity { Id = Guid.NewGuid(), Name = "Attr1" };
        var attribute2 = new AttributeEntity { Id = Guid.NewGuid(), Name = "Attr2" };
        var method1 = new MethodImplementationEntity { Id = Guid.NewGuid() };
        var method2 = new MethodImplementationEntity { Id = Guid.NewGuid() };

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            Inheritance = ClassInheritanceType.Concrete,
            Attributes = [attribute1, attribute2],
            MethodImplementations = [method1, method2],
            BaseClass = new ClassEntity { Id = Guid.NewGuid(), Name = "BaseClass" },
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _validatorMock
            .Setup(v => v.Class.DeleteValidations(classEntity.Id.ToString()));

        _validatorMock
            .Setup(v => v.Attribute.DeleteValidator(attribute1.Id.ToString()));

        _validatorMock
            .Setup(v => v.Attribute.DeleteValidator(attribute2.Id.ToString()));

        _validatorMock
            .Setup(v => v.MethodImplementation.DeleteMethodValidations(method1.Id.ToString()));

        _validatorMock
            .Setup(v => v.MethodImplementation.DeleteMethodValidations(method2.Id.ToString()));

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByNameWithAttributesAndMethods(className))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(className))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Delete(classEntity));

        _classEntityRepositoryMock
            .Setup(r => r.SaveChanges());

        _service.Delete(classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void DeleteShouldThrowWhenAttributeCannotBeDeleted()
    {
        const string className = "MyClass";

        var attribute = new AttributeEntity { Id = Guid.NewGuid() };
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            Attributes = [attribute]
        };

        _classEntityRepositoryMock
            .Setup(x => x.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByNameWithAttributesAndMethods(className))
            .Returns(classEntity);

        _validatorMock
            .Setup(v => v.Class.DeleteValidations(classEntity.Id.ToString()));

        _validatorMock
            .Setup(v => v.Attribute.DeleteValidator(attribute.Id.ToString()))
            .Throws(new InvalidOperationException("Attribute cannot be deleted"));

        _service.Delete(classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void DeleteShouldThrowWhenMethodCannotBeDeleted()
    {
        const string className = "MyClass";

        var method = new MethodImplementationEntity { Id = Guid.NewGuid() };
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            Attributes = [],
            MethodImplementations = [method]
        };

        _classEntityRepositoryMock
            .Setup(x => x.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByNameWithAttributesAndMethods(className))
            .Returns(classEntity);

        _validatorMock
            .Setup(v => v.Class.DeleteValidations(classEntity.Id.ToString()));

        _validatorMock
            .Setup(v => v.MethodImplementation.DeleteMethodValidations(method.Id.ToString()))
            .Throws(new InvalidOperationException("Method cannot be deleted"));

        _service.Delete(classEntity.Id.ToString());
    }
    #endregion

    #region GetAll
    [TestMethod]
    public void GetAllShouldReturnAllClassEntities()
    {
        var expectedClasses = new List<ClassEntity>
        {
            new() { Id = Guid.NewGuid(), Name = "Clase1" },
            new() { Id = Guid.NewGuid(), Name = "Clase2" }
        };

        _classEntityRepositoryMock
            .Setup(repo => repo.GetAll())
            .Returns(expectedClasses);

        var result = _service.GetAll();

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Clase1");
        result[1].Name.Should().Be("Clase2");
    }
    #endregion

    #region Update
    [TestMethod]
    public void UpdateClassSuccess()
    {
        var classId = Guid.NewGuid();
        var originalClassName = "OldName";
        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "Object",
            "System");

        var expectedBaseClass = PredefinedClassEntities.Object;

        var existingClassEntity = new ClassEntity
        {
            Id = classId,
            Name = originalClassName,
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.String,
            BaseClassId = PredefinedClassEntities.String.Id,
            Attributes = []
        };

        _validatorMock
            .Setup(v => v.Class.UpdateValidations(args, classId.ToString()));

        _classEntityRepositoryMock
            .Setup(x => x.GetById(classId))
            .Returns(existingClassEntity);

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName(It.Is<string>(s =>
                s.Equals("Object", StringComparison.OrdinalIgnoreCase))))
            .Returns(expectedBaseClass);

        _classEntityRepositoryMock
            .Setup(r => r.Update(It.Is<ClassEntity>(a =>
                a.Name == args.Name &&
                a.Inheritance == args.Inheritance &&
                a.BaseClass == expectedBaseClass)));

        _classEntityRepositoryMock
            .Setup(x => x.SaveChanges());

        _service.Update(args, classId.ToString());
        _service.SaveChanges();

        existingClassEntity.Should().NotBeNull();
        existingClassEntity.Name.Should().Be(args.Name);
        existingClassEntity.Inheritance.Should().Be(args.Inheritance);
        existingClassEntity.BaseClass.Should().Be(expectedBaseClass);
    }

    #endregion

    #region GetAllAttributes
    [TestMethod]
    public void GetAllAttributesShouldReturnAllAttributes()
    {
        var className = "MyClass";

        var attributes = new List<AttributeEntity>
        {
            new AttributeEntity
            {
                Id = Guid.NewGuid(),
                Name = "Attribute1",
                DataType = PredefinedClassEntities.String,
                Access = Accessibility.Private
            },
            new AttributeEntity
            {
                Id = Guid.NewGuid(),
                Name = "Attribute2",
                DataType = PredefinedPrimitiveTypeEntities.Int,
                Access = Accessibility.Public
            }
        };

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = attributes
        };

        _validatorMock
            .Setup(v => v.Class.GetAllValidations(classEntity.Id.ToString()));

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByIdWithAttributes(classEntity.Id))
            .Returns(classEntity);

        var result = _service.GetAllAttributes(classEntity.Id.ToString());

        result.Should().NotBeNull();
        result.Should().HaveCount(2);

        result[0].Name.Should().Be(attributes[0].Name);
        result[1].Name.Should().Be(attributes[1].Name);
        result[0].DataType.Should().Be(attributes[0].DataType);
        result[1].DataType.Should().Be(attributes[1].DataType);
        result[0].Access.Should().Be(attributes[0].Access);
        result[1].Access.Should().Be(attributes[1].Access);
        result[0].Id.Should().NotBeEmpty();
        result[1].Id.Should().NotBeEmpty();
    }
    #endregion

    #region GetAllMethods
    [TestMethod]
    public void GetAllMethodsShouldReturnAllMethods()
    {
        const string className = "MyClass";

        var methods = new List<MethodImplementationEntity>
        {
            new MethodImplementationEntity
            {
                Id = Guid.NewGuid(),
                MethodSignature = new MethodSignatureEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "Method1",
                    ReturnType = PredefinedPrimitiveTypeEntities.Int
                },
                Access = Accessibility.Private
            },
            new MethodImplementationEntity
            {
                Id = Guid.NewGuid(),
                MethodSignature = new MethodSignatureEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "Method2",
                    ReturnType = PredefinedPrimitiveTypeEntities.Int
                },
                Access = Accessibility.Public
            }
        };

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            BaseClass = PredefinedClassEntities.Object,
            MethodImplementations = methods
        };

        _validatorMock
            .Setup(v => v.Class.GetAllValidations(classEntity.Id.ToString()));

        _validatorMock
            .Setup(v => v.Class.EnsureClassEntityExistsById(classEntity.Id));

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByIdWithMethods(classEntity.Id))
            .Returns(classEntity);

        var result = _service.GetAllMethods(classEntity.Id.ToString());

        result.Should().NotBeNull();
        result.Should().HaveCount(2);

        result[0].MethodSignature.Should().Be(methods[0].MethodSignature);
        result[1].MethodSignature.Should().Be(methods[1].MethodSignature);

        result[0].Access.Should().Be(methods[0].Access);
        result[1].Access.Should().Be(methods[1].Access);

        result[0].Id.Should().NotBeEmpty();
        result[1].Id.Should().NotBeEmpty();
    }
    #endregion

    #region GetClassByIdWithBaseClassAndBaseNamespace
    [TestMethod]
    public void GetClassByIdWithBaseClassAndBaseNamespaceShouldReturnClassWithBaseClassAndNamespace()
    {
        var classId = Guid.NewGuid();
        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "MyClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            BaseNamespace = PredefinedNamespaceEntities.System
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByIdWithBaseClassAndBaseNamespace(classId))
            .Returns(classEntity);

        var result = _service.GetClassByIdWithBaseClassAndBaseNamespace(classId.ToString());

        result.Should().NotBeNull();
        result.Id.Should().Be(classId);
        result.BaseClass.Should().Be(PredefinedClassEntities.Object);
        result.BaseNamespace.Should().Be(PredefinedNamespaceEntities.System);
    }
    #endregion

    #region GetAllClassesWithBaseClassAndBaseNamespace
    [TestMethod]
    public void GetAllClassesWithBaseClassAndBaseNamespaceShouldReturnAllClasses()
    {
        var class1 = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Class1",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            BaseNamespace = PredefinedNamespaceEntities.System
        };

        var class2 = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Class2",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.String,
            BaseNamespace = PredefinedNamespaceEntities.System
        };

        var expectedClasses = new List<ClassEntity> { class1, class2 };

        _classEntityRepositoryMock
            .Setup(r => r.GetAllClassesWithBaseClassAndBaseNamespace())
            .Returns(expectedClasses);

        var result = _service.GetAllClassesWithBaseClassAndBaseNamespace();

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Class1");
        result[1].Name.Should().Be("Class2");
    }

    #endregion

    #region ValidateUpdate
    [TestMethod]
    public void ValidateUpdateShouldCallValidatorWithCorrectValues()
    {
        var classEntity = new ClassEntity
        {
            Name = "SomeClass",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = new ClassEntity { Name = "BaseClass" },
            BaseNamespace = PredefinedNamespaceEntities.System
        };

        _validatorMock
            .Setup(v => v.Class.UpdateValidations(
                It.Is<CreateClassEntityArgs>(args =>
                    args.Name == "SomeClass" &&
                    args.Inheritance == ClassInheritanceType.Abstract &&
                    args.BaseClassName == "BaseClass" &&
                    args.BaseNamespaceName == PredefinedNamespaceEntities.System.Name),
                classEntity.Id.ToString()))
            .Verifiable();

        _service.ValidateUpdate(classEntity);
    }

    #region failure
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ValidateUpdateShouldWrapExceptionWithCustomMessage()
    {
        var classEntity = new ClassEntity
        {
            Name = "ChildClass",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = new ClassEntity { Name = "ConcreteBase" },
            BaseNamespace = PredefinedNamespaceEntities.System
        };

        _validatorMock
            .Setup(v => v.Class.UpdateValidations(
                It.Is<CreateClassEntityArgs>(args =>
                    args.Name == "ChildClass" &&
                    args.Inheritance == ClassInheritanceType.Abstract &&
                    args.BaseClassName == "ConcreteBase" &&
                    args.BaseNamespaceName == PredefinedNamespaceEntities.System.Name),
                "ChildClass"));

        _service.ValidateUpdate(classEntity);
    }
    #endregion
    #endregion

    #region InheritInterface
    #region Success
    [TestMethod]
    public void InheritInterfaceShouldAddInterfaceWhenValid()
    {
        var classId = Guid.NewGuid();
        var classIdString = classId.ToString();
        const string interfaceName = "IAuditable";

        var interfaceEntity = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = interfaceName,
            MethodSignatures = []
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "Usuario",
            InheritedInterfaces = [],
            MethodImplementations = []
        };

        var args = new InheritInterfaceArgs(interfaceName);

        _validatorMock
            .Setup(v => v.Class.InheritInterfaceValidations(classIdString, args));

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classId))
            .Returns(classEntity);

        _interfaceEntityLogicMock
            .Setup(l => l.GetInterfaceByName(interfaceName))
            .Returns(interfaceEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Update(classEntity));

        _classEntityRepositoryMock
            .Setup(r => r.SaveChanges());

        _service.InheritInterface(classIdString, args);

        classEntity.InheritedInterfaces.Should().ContainSingle(i => i.Id == interfaceEntity.Id);
    }
    #endregion

    #region Failure
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void InheritInterfaceShouldThrowWhenInvalidInterfaceName(string name)
    {
        var classId = Guid.NewGuid();
        var classIdString = classId.ToString();

        var args = new InheritInterfaceArgs(name);

        _service.InheritInterface(classIdString, args);
    }
    #endregion
    #endregion
    #endregion
}
