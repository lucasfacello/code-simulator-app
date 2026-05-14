using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Class.Validator;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Class;

[TestClass]
public sealed class ClassEntityValidatorTests
{
    private Mock<IClassEntityRepository> _classEntityRepositoryMock = null!;
    private Mock<IAttributeEntityRepository> _attributeEntityRepositoryMock = null!;
    private Mock<IMethodImplementationEntityRepository> _methodEntityRepositoryMock = null!;
    private Mock<INamespaceEntityRepository> _namespaceEntityRepositoryMock = null!;
    private Mock<IInterfaceEntityRepository> _interfaceEntityRepositoryMock = null!;
    private ClassEntityValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _classEntityRepositoryMock = new Mock<IClassEntityRepository>(MockBehavior.Strict);
        _attributeEntityRepositoryMock = new Mock<IAttributeEntityRepository>(MockBehavior.Strict);
        _methodEntityRepositoryMock = new Mock<IMethodImplementationEntityRepository>(MockBehavior.Strict);
        _namespaceEntityRepositoryMock = new Mock<INamespaceEntityRepository>(MockBehavior.Strict);
        _interfaceEntityRepositoryMock = new Mock<IInterfaceEntityRepository>(MockBehavior.Strict);
        _validator = new ClassEntityValidator(
            _classEntityRepositoryMock.Object,
            _attributeEntityRepositoryMock.Object,
            _methodEntityRepositoryMock.Object,
            _namespaceEntityRepositoryMock.Object,
            _interfaceEntityRepositoryMock.Object);
    }

    #region CreateValidations
    #region Success
    [TestMethod]
    public void CreateValidationsShouldSucceedWhenAllValidationsPass()
    {
        var args = new CreateClassEntityArgs(
            "NewClass",
            "Concrete",
            "Object",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "NewClass" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "Object" }))))
            .Returns(true);

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(PredefinedNamespaceEntities.System))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("Object"))
            .Returns(new ClassEntity { Name = "Object", Inheritance = ClassInheritanceType.Concrete });

        _validator.CreateValidations(args);
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityAlreadyExistsException))]
    public void CreateValidationsShouldThrowWhenClassAlreadyExists()
    {
        var args = new CreateClassEntityArgs(
            "ExistingClass",
            "Concrete",
            "Object",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "ExistingClass" }))))
            .Returns(true);

        _validator.CreateValidations(args);
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void CreateValidationsShouldThrowWhenBaseClassDoesNotExist()
    {
        var args = new CreateClassEntityArgs(
            "MyClass",
            "Concrete",
            "NonExistentBaseClass",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "MyClass" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "NonExistentBaseClass" }))))
            .Returns(false);

        _validator.CreateValidations(args);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateValidationsShouldThrowWhenBaseClassIsSealed()
    {
        var args = new CreateClassEntityArgs(
            "MyClass",
            "Concrete",
            "SealedBase",
            "System");

        var sealedBase = new ClassEntity
        {
            Name = "SealedBase",
            Inheritance = ClassInheritanceType.Sealed
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "MyClass" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "SealedBase" }))))
            .Returns(true);

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(PredefinedNamespaceEntities.System))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("SealedBase"))
            .Returns(sealedBase);

        _validator.CreateValidations(args);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateValidationsShouldFailWhenAbstractClassInheritsConcreteBase()
    {
        var args = new CreateClassEntityArgs(
            "NewClass",
            "Abstract",
            "BaseClass",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "NewClass" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "BaseClass" }))))
            .Returns(true);

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(PredefinedNamespaceEntities.System))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("BaseClass"))
            .Returns(new ClassEntity { Name = "BaseClass", Inheritance = ClassInheritanceType.Concrete });

        _validator.CreateValidations(args);
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void CreateValidationsShouldFailWhenBaseNamespaceDoesNotExist()
    {
        var args = new CreateClassEntityArgs(
            "NewClass",
            "Concrete",
            "Object",
            "NonExistentNamespace");

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "NewClass" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Name = "Object" }))))
            .Returns(true);

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(new NamespaceEntity { Name = "NonExistentNamespace" }))))
            .Returns(false);

        _validator.CreateValidations(args);
    }

    #endregion
    #endregion

    #region DeleteValidations
    #region Success
    [TestMethod]
    public void DeleteValidationsShouldSucceedWhenAllValidationsPass()
    {
        var className = "ValidClass";

        var classToDelete = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classToDelete.Id))
            .Returns(classToDelete);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(classToDelete))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([classToDelete]);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(className))
            .Returns(classToDelete);

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithParameters())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithLocalVariables())
            .Returns([]);

        _validator.DeleteValidations(classToDelete.Id.ToString());
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void DeleteValidationsShouldThrowWhenClassDoesNotExist()
    {
        var className = "NonExistentClass";
        var classToDelete = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classToDelete.Id))
            .Returns(classToDelete);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(false);

        _validator.DeleteValidations(classToDelete.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenClassIsPredefined()
    {
        var predefinedClass = PredefinedClassEntities.Object;
        var classId = predefinedClass.Id;

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p(predefinedClass))))
            .Returns(true);

        _validator.DeleteValidations(classId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenClassIsInherited()
    {
        var baseClassName = "BaseClass";

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = baseClassName,
            Inheritance = ClassInheritanceType.Concrete,
            Attributes = []
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "DerivedClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = baseClass.Id,
            BaseClass = baseClass,
            Attributes = []
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(baseClass.Id))
            .Returns(baseClass);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(baseClass))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([derivedClass]);

        _validator.DeleteValidations(baseClass.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenClassIsUsedAsAttributeType()
    {
        var classEntityId = Guid.NewGuid();
        var classEntityName = "MyClass";

        var classEntity = new ClassEntity
        {
            Id = classEntityId,
            Name = classEntityName,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        var usedAttribute = new AttributeEntity
        {
            Name = "Attr",
            DataTypeId = classEntityId,
            ClassAssociated = new ClassEntity { Name = "OtherClass" }
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntityId))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(classEntityName))
            .Returns(new ClassEntity { Id = classEntityId, Name = classEntityName });

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([usedAttribute]);

        _validator.DeleteValidations(classEntityId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenClassIsUsedAsMethodReturnType()
    {
        var classEntityId = Guid.NewGuid();
        const string classEntityName = "MyClass";

        var classEntity = new ClassEntity
        {
            Id = classEntityId,
            Name = classEntityName,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        var methodSignature = new MethodSignatureEntity
        {
            Name = "MyMethod",
            ReturnTypeId = classEntityId
        };

        var usedMethod = new MethodImplementationEntity
        {
            MethodSignature = methodSignature,
            ClassAssociated = new ClassEntity { Name = "OtherClass" }
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(classEntityName))
            .Returns(new ClassEntity { Id = classEntityId, Name = classEntityName });

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithParameters())
            .Returns([usedMethod]);

        _validator.DeleteValidations(classEntityId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenClassIsUsedAsParameter()
    {
        var classEntityId = Guid.NewGuid();
        const string classEntityName = "MyClass";

        var classEntity = new ClassEntity
        {
            Id = classEntityId,
            Name = classEntityName,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        var methodSignature = new MethodSignatureEntity
        {
            Name = "MyMethod",
            ReturnTypeId = classEntityId,
            Parameters =
            [
            new ParameterEntity { DataTypeId = classEntityId }
            ]
        };

        var usedMethod = new MethodImplementationEntity
        {
            MethodSignature = methodSignature,
            ClassAssociated = new ClassEntity { Name = "SomeOtherClass" }
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(classEntityName))
            .Returns(new ClassEntity { Id = classEntityId, Name = classEntityName });

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAll())
            .Returns([usedMethod]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithParameters())
            .Returns([usedMethod]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithLocalVariables())
            .Returns([usedMethod]);

        _validator.DeleteValidations(classEntityId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenClassIsUsedAsLocalVariable()
    {
        var classEntityId = Guid.NewGuid();
        const string classEntityName = "MyClass";

        var classEntity = new ClassEntity { Id = classEntityId, Name = classEntityName };

        var methodSignature = new MethodSignatureEntity
        {
            Name = "MyMethod",
            ReturnTypeId = classEntityId
        };

        var usedMethod = new MethodImplementationEntity
        {
            MethodSignature = methodSignature,
            ClassAssociated = new ClassEntity { Name = "SomeOtherClass" },
            LocalVariables =
            [
                new LocalVariableEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "tempVar",
                    DataTypeId = classEntityId,
                    DataType = classEntity,
                    MethodImplementationId = Guid.NewGuid()
                }

            ]
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(classEntityName))
            .Returns(new ClassEntity { Id = classEntityId, Name = classEntityName });

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAll())
            .Returns([usedMethod]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithParameters())
            .Returns([usedMethod]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithLocalVariables())
            .Returns([usedMethod]);

        _validator.DeleteValidations(classEntity.Id.ToString());
    }

    #endregion
    #endregion

    #region UpdateValidations
    #region Success
    [TestMethod]
    public void UpdateValidationsShouldSucceedWhenAllValidationsPass()
    {
        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "ValidBase",
            "System");

        const string currentName = "OldClass";

        var baseClass = new ClassEntity
        {
            Name = "ValidBase",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = null
        };

        var classBeingUpdated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = currentName
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classBeingUpdated.Id))
            .Returns(classBeingUpdated);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classBeingUpdated))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(new ClassEntity { Name = "NewName" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(baseClass))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("ValidBase"))
            .Returns(baseClass);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(currentName))
            .Returns(classBeingUpdated);

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithParameters())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithLocalVariables())
            .Returns([]);

        _validator.UpdateValidations(args, classBeingUpdated.Id.ToString());
    }

    [TestMethod]
    public void UpdateValidationsShouldSucceedWhenNameDoesNotChange()
    {
        const string name = "MyClass";

        var args = new CreateClassEntityArgs(
            name,
            "Concrete",
            "Object",
            "System");

        var classEntity = new ClassEntity { Id = Guid.NewGuid(), Name = name };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classEntity))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(PredefinedClassEntities.Object))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("Object"))
            .Returns(PredefinedClassEntities.Object);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(name))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithParameters())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithLocalVariables())
            .Returns([]);

        _validator.UpdateValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    public void UpdateValidationsShouldSucceedWhenBecomingAbstractAndBaseIsValid()
    {
        var args = new CreateClassEntityArgs(
            "MyClass",
            "Abstract",
            "ValidBase",
            "System");

        const string currentName = "MyClass";

        var baseClass = new ClassEntity
        {
            Name = "ValidBase",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = null
        };

        var classBeingUpdated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = currentName,
            BaseClass = baseClass
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classBeingUpdated.Id))
            .Returns(classBeingUpdated);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classBeingUpdated))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(new ClassEntity { Name = "MyClass" }))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(baseClass))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("ValidBase"))
            .Returns(baseClass);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(currentName))
            .Returns(classBeingUpdated);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithParameters())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithLocalVariables())
            .Returns([]);

        _validator.UpdateValidations(args, classBeingUpdated.Id.ToString());
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void UpdateValidationsShouldThrowWhenClassDoesNotExist()
    {
        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "Object",
            "System");

        var classId = Guid.NewGuid();

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(false);

        _validator.UpdateValidations(args, classId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void UpdateValidationsShouldThrowWhenClassIsPredefined()
    {
        var classEntity = PredefinedClassEntities.Object;

        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "Dynamic",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(classEntity))))
            .Returns(true);

        _validator.UpdateValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void UpdateValidationsShouldThrowWhenClassIsInherited()
    {
        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            Inheritance = ClassInheritanceType.Concrete,
            Attributes = []
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "DerivedClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = baseClass.Id,
            BaseClass = baseClass,
            Attributes = []
        };

        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "Object",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.GetById(baseClass.Id))
            .Returns(baseClass);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(baseClass))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([derivedClass, baseClass]);

        _validator.UpdateValidations(args, baseClass.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(EntityAlreadyExistsException))]
    public void UpdateValidationsShouldThrowWhenNewNameAlreadyExists()
    {
        var classId = Guid.NewGuid();

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "OldName",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "Object",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classId))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p.Invoke(classEntity))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p.Invoke(new ClassEntity { Name = "NewName" }))))
            .Returns(true);

        _validator.UpdateValidations(args, classId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void UpdateValidationsShouldThrowWhenBaseClassDoesNotExist()
    {
        var classId = Guid.NewGuid();
        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "OldName",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "BaseClass",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classId))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p(classEntity))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p.Invoke(new ClassEntity { Name = "NewName" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p.Invoke(new ClassEntity { Name = "BaseClass" }))))
            .Returns(false);

        _validator.UpdateValidations(args, classId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void UpdateValidationsShouldThrowWhenBaseClassIsSealed()
    {
        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "SealedClass",
            "System");

        var sealedClass = new ClassEntity
        {
            Name = "SealedClass",
            Inheritance = ClassInheritanceType.Sealed
        };

        var classBeingUpdated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "OldClass",
            BaseClass = sealedClass,
            BaseClassId = sealedClass.Id
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classBeingUpdated.Id))
            .Returns(classBeingUpdated);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(new ClassEntity { Name = "OldClass" }))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p(classBeingUpdated))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(new ClassEntity { Name = "NewName" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(sealedClass))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(sealedClass.Name))
            .Returns(sealedClass);

        _validator.UpdateValidations(args, classBeingUpdated.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void UpdateValidationsShouldThrowWhenInheritanceCycleIsIndirect()
    {
        const string className = "A";
        const string baseClassName = "B";

        var args = new CreateClassEntityArgs(
            "A",
            "Concrete",
            baseClassName,
            "System");

        var classA = new ClassEntity { Id = Guid.NewGuid(), Name = "A" };
        var classC = new ClassEntity { Name = "C", Inheritance = ClassInheritanceType.Concrete, BaseClass = classA };
        var classB = new ClassEntity { Name = "B", Inheritance = ClassInheritanceType.Concrete, BaseClass = classC };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classA.Id))
            .Returns(classA);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classA))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classB))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classB))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(args.BaseClassName))
            .Returns(classB);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("A"))
            .Returns(classA);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("B"))
            .Returns(classB);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("C"))
            .Returns(classC);

        _validator.UpdateValidations(args, classA.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void UpdateValidationsShouldThrowWhenInheritanceCycleIsDirect()
    {
        const string className = "MyClass";

        var args = new CreateClassEntityArgs(
            "MyClass",
            "Concrete",
            "MyClass",
            "System");

        var classEntity = new ClassEntity { Id = Guid.NewGuid(), Name = className };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classEntity))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classEntity))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classEntity))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("MyClass"))
            .Returns(classEntity);

        _validator.UpdateValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void UpdateValidationsShouldThrowWhenClassIsUsedAsAttributeType()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "MyClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        var usedAttribute = new AttributeEntity
        {
            Name = "Attr",
            DataTypeId = classEntity.Id,
            ClassAssociated = new ClassEntity { Name = "OtherClass" }
        };

        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "Object",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classEntity))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(new ClassEntity { Name = "NewName" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classEntity.BaseClass))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(classEntity.BaseClass.Name))
            .Returns(PredefinedClassEntities.Object);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(classEntity.Name))
            .Returns(classEntity);

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([usedAttribute]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAll())
            .Returns([]);

        _validator.UpdateValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void UpdateValidationsShouldThrowWhenClassIsUsedAsMethodReturnType()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "MyClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        var methodSignature = new MethodSignatureEntity
        {
            Name = "MyMethod",
            ReturnTypeId = classEntity.Id
        };

        var usedMethod = new MethodImplementationEntity
        {
            MethodSignature = methodSignature,
            ClassAssociated = new ClassEntity { Name = "OtherClass" }
        };

        var args = new CreateClassEntityArgs(
            "NewName",
            "Concrete",
            "Object",
            "System");

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classEntity))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(new ClassEntity { Name = "NewName" }))))
            .Returns(false);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classEntity.BaseClass))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(classEntity.BaseClass.Name))
            .Returns(PredefinedClassEntities.Object);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(classEntity.Name))
            .Returns(classEntity);

        _attributeEntityRepositoryMock
            .Setup(a => a.GetAll())
            .Returns([]);

        _methodEntityRepositoryMock
            .Setup(m => m.GetAllMethodsWithParameters())
            .Returns([usedMethod]);

        _validator.UpdateValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void UpdateValidationsShouldFailWhenBecomingAbstractAndBaseIsConcrete()
    {
        var args = new CreateClassEntityArgs(
            "MyClass",
            "Abstract",
            "ConcreteBase",
            "System");

        const string currentName = "MyClass";

        var baseClass = new ClassEntity
        {
            Name = "ConcreteBase",
            Inheritance = ClassInheritanceType.Concrete
        };

        var classBeingUpdated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = currentName,
            BaseClass = baseClass
        };

        _classEntityRepositoryMock
            .Setup(r => r.GetById(classBeingUpdated.Id))
            .Returns(classBeingUpdated);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(classBeingUpdated))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(new ClassEntity { Name = "MyClass" }))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p => p(baseClass))))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName("ConcreteBase"))
            .Returns(baseClass);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByName(currentName))
            .Returns(classBeingUpdated);

        _classEntityRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _validator.UpdateValidations(args, classBeingUpdated.Id.ToString());
    }
    #endregion
    #endregion

    #region GetAllValidations
    #region Success
    [TestMethod]
    public void GetAllValidationsShouldSucceedWhenClassExists()
    {
        var classId = Guid.NewGuid();

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "TestClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p(classEntity))))
            .Returns(true);

        _validator.GetAllValidations(classId.ToString());
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void GetAllValidationsShouldThrowWhenClassDoesNotExist()
    {
        var className = "NonExistentClass";

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "className",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(p =>
                p(classEntity))))
            .Returns(false);

        _validator.GetAllValidations(classEntity.Id.ToString());
    }
    #endregion
    #endregion

    #region InheritInterfaceValidations
    #region Success
    [TestMethod]
    public void InheritInterfaceValidationsShouldSucceedWhenAllValidationsPass()
    {
        var classId = Guid.NewGuid();
        var args = new InheritInterfaceArgs("ITest");

        var returnTypeId = Guid.NewGuid();

        var methodSignature = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = returnTypeId,
            Parameters = []
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "User",
            MethodImplementations =
            [
                new MethodImplementationEntity
                {
                    MethodSignature = new MethodSignatureEntity
                    {
                        Name = "DoSomething",
                        ReturnTypeId = returnTypeId,
                        Parameters = []
                    }
                }

            ],
            InheritedInterfaces = []
        };

        var interfaceEntity = new InterfaceEntity
        {
            Name = "ITest",
            MethodSignatures = [methodSignature]
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(i => i.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByIdWithMethodImplementations(classId))
            .Returns(classEntity);

        _interfaceEntityRepositoryMock
            .Setup(i => i.GetInterfaceByNameWithMethodSignatures("ITest"))
            .Returns(interfaceEntity);

        _classEntityRepositoryMock
            .Setup(c => c.GetClassByIdWithInheritedInterfaces(classId))
            .Returns(classEntity);

        _interfaceEntityRepositoryMock
            .Setup(i => i.GetInterfaceByName("ITest"))
            .Returns(interfaceEntity);

        _validator.InheritInterfaceValidations(classId.ToString(), args);
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void InheritInterfaceValidationsShouldThrowWhenClassDoesNotExist()
    {
        var classId = Guid.NewGuid();
        var args = new InheritInterfaceArgs("ITest");

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(new ClassEntity { Id = classId, Name = "NonExistentClass" }))))
            .Returns(false);

        _validator.InheritInterfaceValidations(classId.ToString(), args);
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void InheritInterfaceValidationsShouldThrowWhenInterfaceDoesNotExist()
    {
        var classId = Guid.NewGuid();
        var classEntity = new ClassEntity { Id = classId, Name = "MyClass" };
        var args = new InheritInterfaceArgs("ITest");

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<ClassEntity, bool>>(predicate =>
                predicate(classEntity))))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(i => i.Exists(It.Is<Func<InterfaceEntity, bool>>(predicate =>
                predicate(new InterfaceEntity { Name = args.InterfaceName }))))
            .Returns(false);

        _validator.InheritInterfaceValidations(classId.ToString(), args);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void InheritInterfaceValidationsShouldThrowWhenMethodNotImplemented()
    {
        var classId = Guid.NewGuid();
        var args = new InheritInterfaceArgs("ITest");

        var methodSignature = new MethodSignatureEntity
        {
            Name = "DoSomething1",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = []
        };

        var methodImplementation = new MethodImplementationEntity
        {
            MethodSignature = methodSignature
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "User",
            MethodImplementations = [methodImplementation]
        };

        var methodSignature2 = new MethodSignatureEntity
        {
            Name = "DoSomething2",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = []
        };

        var interfaceEntity = new InterfaceEntity
        {
            Name = "ITest",
            MethodSignatures = [methodSignature2]
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(i => i.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByIdWithMethodImplementations(classId))
            .Returns(classEntity);

        _interfaceEntityRepositoryMock
            .Setup(i => i.GetInterfaceByNameWithMethodSignatures("ITest"))
            .Returns(interfaceEntity);

        _validator.InheritInterfaceValidations(classId.ToString(), args);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void InheritInterfaceValidationsShouldThrowWhenMethodNotImplemented2()
    {
        var classId = Guid.NewGuid();
        var args = new InheritInterfaceArgs("ITest");

        var methodSignature = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = []
        };

        var methodImplementation = new MethodImplementationEntity
        {
            MethodSignature = methodSignature
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "User",
            MethodImplementations = [methodImplementation]
        };

        var methodSignature2 = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Bool.Id,
            Parameters = []
        };

        var interfaceEntity = new InterfaceEntity
        {
            Name = "ITest",
            MethodSignatures = [methodSignature2]
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(i => i.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByIdWithMethodImplementations(classId))
            .Returns(classEntity);

        _interfaceEntityRepositoryMock
            .Setup(i => i.GetInterfaceByNameWithMethodSignatures("ITest"))
            .Returns(interfaceEntity);

        _validator.InheritInterfaceValidations(classId.ToString(), args);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void InheritInterfaceValidationsShouldThrowWhenMethodNotImplemented3()
    {
        var classId = Guid.NewGuid();
        var args = new InheritInterfaceArgs("ITest");

        var methodSignature = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = []
        };

        var methodImplementation = new MethodImplementationEntity
        {
            MethodSignature = methodSignature
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "User",
            MethodImplementations = [methodImplementation]
        };

        var parameterEntity = new ParameterEntity
        {
            Name = "param1",
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var methodSignature2 = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [parameterEntity]
        };

        var interfaceEntity = new InterfaceEntity
        {
            Name = "ITest",
            MethodSignatures = [methodSignature2]
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(i => i.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByIdWithMethodImplementations(classId))
            .Returns(classEntity);

        _interfaceEntityRepositoryMock
            .Setup(i => i.GetInterfaceByNameWithMethodSignatures("ITest"))
            .Returns(interfaceEntity);

        _validator.InheritInterfaceValidations(classId.ToString(), args);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void InheritInterfaceValidationsShouldThrowWhenMethodNotImplemented4()
    {
        var classId = Guid.NewGuid();
        var args = new InheritInterfaceArgs("ITest");

        var parameterEntity = new ParameterEntity
        {
            Name = "param1",
            DataTypeId = PredefinedPrimitiveTypeEntities.Bool.Id
        };

        var methodSignature = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [parameterEntity]
        };

        var methodImplementation = new MethodImplementationEntity
        {
            MethodSignature = methodSignature
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "User",
            MethodImplementations = [methodImplementation]
        };

        var parameterEntity1 = new ParameterEntity
        {
            Name = "param1",
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var methodSignature2 = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [parameterEntity1]
        };

        var interfaceEntity = new InterfaceEntity
        {
            Name = "ITest",
            MethodSignatures = [methodSignature2]
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(i => i.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByIdWithMethodImplementations(classId))
            .Returns(classEntity);

        _interfaceEntityRepositoryMock
            .Setup(i => i.GetInterfaceByNameWithMethodSignatures("ITest"))
            .Returns(interfaceEntity);

        _validator.InheritInterfaceValidations(classId.ToString(), args);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void InheritInterfaceValidationsShouldThrowWhenClassAlreadyInheritsInterface()
    {
        var classId = Guid.NewGuid();
        var interfaceId = Guid.NewGuid();
        var args = new InheritInterfaceArgs("ITest");

        var methodSignature = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = []
        };

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "User",
            MethodImplementations =
            [
                new MethodImplementationEntity
                {
                    MethodSignature = methodSignature
                }

            ],
            InheritedInterfaces =
            [
                new InterfaceEntity { Id = interfaceId, Name = "ITest" }
            ]
        };

        var interfaceEntity = new InterfaceEntity
        {
            Id = interfaceId,
            Name = "ITest",
            MethodSignatures = [methodSignature]
        };

        _classEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(i => i.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _classEntityRepositoryMock
            .Setup(r => r.GetClassByIdWithMethodImplementations(classId))
            .Returns(classEntity);

        _interfaceEntityRepositoryMock
            .Setup(i => i.GetInterfaceByNameWithMethodSignatures("ITest"))
            .Returns(interfaceEntity);

        _classEntityRepositoryMock
            .Setup(c => c.GetClassByIdWithInheritedInterfaces(classId))
            .Returns(classEntity);

        _interfaceEntityRepositoryMock
            .Setup(i => i.GetInterfaceByName("ITest"))
            .Returns(interfaceEntity);

        _validator.InheritInterfaceValidations(classId.ToString(), args);
    }
    #endregion
    #endregion
}
