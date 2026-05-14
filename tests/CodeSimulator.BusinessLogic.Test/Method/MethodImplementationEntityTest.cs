using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Method;

[TestClass]
public sealed class MethodImplementationEntityTest
{
    private Mock<IMethodImplementationEntityRepository> _methodLogicMock = null;
    private Mock<IClassEntityLogic> _classLogicMock = null;
    private Mock<IMethodSignatureEntityLogic> _methodSignatureLogicMock = null;
    private Mock<IMethodImplementationEntityValidator> _methodEntityValidatorMock = null;
    private MethodImplementationEntityLogic _service = null;

    [TestInitialize]
    public void Initialize()
    {
        _methodLogicMock = new Mock<IMethodImplementationEntityRepository>(MockBehavior.Strict);
        _classLogicMock = new Mock<IClassEntityLogic>(MockBehavior.Strict);
        _methodSignatureLogicMock = new Mock<IMethodSignatureEntityLogic>(MockBehavior.Strict);
        _methodEntityValidatorMock = new Mock<IMethodImplementationEntityValidator>(MockBehavior.Strict);
        _service = new MethodImplementationEntityLogic(_classLogicMock.Object,
            _methodSignatureLogicMock.Object, _methodLogicMock.Object, _methodEntityValidatorMock.Object);
    }
    #region Success
    [TestMethod]
    public void CreateMethodSuccess()
    {
        var args = new CreateMethodImplementationEntityArgs("Name", "Abstract", "Int", "Public", "Instance");

        var classToAddMethod = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = [],
        };

        var expectedDataType = PredefinedPrimitiveTypeEntities.Int;

        var methodSignatureId = Guid.NewGuid();
        var methodSignature = new MethodSignatureEntity
        {
            Id = methodSignatureId,
            Name = args.Name,
            ReturnType = expectedDataType,
            ReturnTypeId = expectedDataType.Id
        };

        _classLogicMock
            .Setup(x => x.GetClassByIdWithBaseClassAndBaseNamespace(classToAddMethod.Id.ToString()))
            .Returns(classToAddMethod);

        _methodEntityValidatorMock
            .Setup(x => x.CreateMethodValidations(
                It.Is<CreateMethodImplementationEntityArgs>(a =>
                    a.Name == args.Name &&
                    a.ReturnTypeName == args.ReturnTypeName &&
                    a.Access == args.Access &&
                    a.InheritanceType == args.InheritanceType),
                It.Is<string>(s => s == classToAddMethod.Id.ToString())));

        _methodSignatureLogicMock
            .Setup(x => x.Create(
                It.Is<CreateMethodSignatureEntityArgs>(a =>
                    a.Name == args.Name &&
                    a.ReturnTypeName == args.ReturnTypeName)))
            .Returns(methodSignatureId);

        _methodSignatureLogicMock
            .Setup(x => x.GetMethodSignatureById(methodSignatureId))
            .Returns(methodSignature);

        _methodLogicMock
            .Setup(x => x.Create(It.Is<MethodImplementationEntity>(a =>
                a.ClassAssociatedId == classToAddMethod.Id &&
                a.ClassAssociated == classToAddMethod &&
                a.Access == args.Access &&
                a.InheritanceType == args.InheritanceType &&
                a.MethodSignatureId == methodSignatureId &&
                a.MethodSignature == methodSignature)));

        _methodSignatureLogicMock
            .Setup(x => x.SaveChanges());

        _methodLogicMock
            .Setup(x => x.SaveChanges());

        var result = _service.Create(args, classToAddMethod.Id.ToString());

        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.ClassAssociatedId.Should().Be(classToAddMethod.Id);
        result.ClassAssociated.Should().Be(classToAddMethod);
        result.Access.Should().Be(args.Access);
        result.InheritanceType.Should().Be(args.InheritanceType);
        result.LocalVariables.Should().BeEmpty();
        result.MethodSignature.Should().Be(methodSignature);
        result.MethodSignatureId.Should().Be(methodSignatureId);
        result.MethodSignature.MethodImplementation.Should().Be(result);
    }

    [TestMethod]
    public void CreateMethodWithAbstractInheritanceTypeShouldMakeClassAbstract()
    {
        const string className = "MyClass";
        var classId = Guid.NewGuid();
        var returnTypeId = Guid.NewGuid();

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = className,
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = null,
            Attributes = [],
        };

        var returnType = new PrimitiveTypeEntity
        {
            Id = returnTypeId,
            Name = "int"
        };

        var args = new CreateMethodImplementationEntityArgs(
            "MyAbstractMethod",
            "Abstract",
            "int",
            "Public",
            "Instance");

        var methodSignatureId = Guid.NewGuid();
        var methodSignature = new MethodSignatureEntity
        {
            Id = methodSignatureId,
            Name = args.Name,
            ReturnType = returnType,
            ReturnTypeId = returnType.Id
        };

        _methodSignatureLogicMock
            .Setup(x => x.Create(
                It.Is<CreateMethodSignatureEntityArgs>(a =>
                    a.Name == args.Name &&
                    a.ReturnTypeName == args.ReturnTypeName)))
            .Returns(methodSignatureId);

        _methodSignatureLogicMock
            .Setup(x => x.GetMethodSignatureById(methodSignatureId))
            .Returns(methodSignature);

        _classLogicMock
            .Setup(x => x.GetClassByIdWithBaseClassAndBaseNamespace(classEntity.Id.ToString()))
            .Returns(classEntity);

        _classLogicMock
            .Setup(x => x.ValidateUpdate(It.Is<ClassEntity>(c => c.Name == className)));

        _classLogicMock
            .Setup(x => x.SaveChanges());

        _methodEntityValidatorMock
            .Setup(x => x.CreateMethodValidations(args, classEntity.Id.ToString()));

        _methodLogicMock
            .Setup(x => x.Create(It.IsAny<MethodImplementationEntity>()));

        _methodSignatureLogicMock
            .Setup(x => x.SaveChanges());

        _methodLogicMock
            .Setup(x => x.SaveChanges());

        var result = _service.Create(args, classEntity.Id.ToString());

        result.Should().NotBeNull();
        result.InheritanceType.Should().Be(MethodInheritanceType.Abstract);
        classEntity.Inheritance.Should().Be(ClassInheritanceType.Abstract);
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CreateMethodArgsWithInvalidAccessFailure()
    {
        _ = new CreateMethodImplementationEntityArgs(
            "TestMethod",
            "Abstract",
            "Int",
            "InvalidAccess",
            "Instance");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CreateMethodWithInvalidInheritanceFailure()
    {
        var args = new CreateMethodImplementationEntityArgs("TestMethod", "InvalidInheritance", "Int", "Public", "Instance");
        var classToAddMethod = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object
        };
        _service.Create(args, classToAddMethod.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CreateMethodWithInvalidScopeFailure()
    {
        var args = new CreateMethodImplementationEntityArgs("TestMethod", "Abstract", "Int", "Public", "InvalidScope");
        var classToAddMethod = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object
        };
        _service.Create(args, classToAddMethod.Name);
    }

    #endregion

    #region Methods

    #region GetMethodById

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void GetMethodByIdWhenDoesNotExistsShouldThrowException()
    {
        var methodEntityId = Guid.NewGuid().ToString();

        _methodLogicMock
            .Setup(x => x.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(false);

        _service.GetMethodById(methodEntityId);

        _methodLogicMock
            .Verify(x => x.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()), Times.Once);
    }

    #endregion

    #region AssociateMethod

    [TestMethod]
    public void AssociateMethodShouldCreateMethodAssociationAndSave()
    {
        var parentId = Guid.NewGuid();
        var childId = Guid.NewGuid();
        var returnTypeId = Guid.NewGuid();
        var classId = Guid.NewGuid();

        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "SomeClass",
            Inheritance = ClassInheritanceType.Abstract,
            Attributes = []
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentMethod",
            ReturnTypeId = returnTypeId,
            ReturnType = PredefinedPrimitiveTypeEntities.Int
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = parentId,
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociatedId = classId,
            ClassAssociated = classEntity,
            InheritanceType = MethodInheritanceType.Abstract,
            Access = Accessibility.Public,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var sonMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "SonMethod",
            ReturnTypeId = returnTypeId,
            ReturnType = PredefinedPrimitiveTypeEntities.Int
        };

        var sonMethod = new MethodImplementationEntity
        {
            Id = childId,
            MethodSignatureId = sonMethodSignature.Id,
            MethodSignature = sonMethodSignature,
            ClassAssociatedId = classId,
            ClassAssociated = classEntity,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Private,
            ParentAssociations = [],
            ChildAssociations = []
        };

        _methodLogicMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(sonMethod));

        _methodLogicMock
            .Setup(r => r.GetMethodById(parentId))
            .Returns(parentMethod);

        _methodLogicMock
            .Setup(r => r.GetMethodById(childId))
            .Returns(sonMethod);

        _methodEntityValidatorMock
            .Setup(v => v.AssociateMethodsValidator(parentMethod, sonMethod));

        MethodAssociationEntity? capturedAssociation = null;

        _methodLogicMock
            .Setup(r => r.CreateAssociation(It.IsAny<MethodAssociationEntity>()))
            .Callback<MethodAssociationEntity>(ma => capturedAssociation = ma);

        _methodLogicMock
            .Setup(r => r.SaveChanges());

        _methodEntityValidatorMock
            .Setup(v => v.InheritsFrom(It.IsAny<ClassEntity>(), It.IsAny<ClassEntity>()))
            .Returns(false);

        _methodEntityValidatorMock
            .Setup(v => v.ValidateFormOfInvokation(It.IsAny<MethodAssociationEntity>()));

        _service.AssociateMethod(parentId.ToString(), childId.ToString());

        _methodLogicMock.Verify(r => r.CreateAssociation(It.IsAny<MethodAssociationEntity>()), Times.Once);
        _methodLogicMock.Verify(r => r.SaveChanges(), Times.Once);
        _methodEntityValidatorMock.Verify(v => v.AssociateMethodsValidator(parentMethod, sonMethod), Times.Once);

        capturedAssociation.Should().NotBeNull();
        capturedAssociation.Id.Should().NotBeEmpty();
        capturedAssociation.ParentMethodImplementationId.Should().Be(parentId);
        capturedAssociation.ParentMethodImplementation.Should().Be(parentMethod);
        capturedAssociation.ChildMethodImplementationId.Should().Be(childId);
        capturedAssociation.ChildMethodImplementation.Should().Be(sonMethod);
    }

    #endregion

    #region Associate

    [TestMethod]
    public void AssociateMethodShouldSetInvokationTypeToThisWhenParentAndChildAreInSameClass()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnTypeId = Guid.NewGuid()
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnTypeId = Guid.NewGuid()
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        _methodLogicMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(childMethod));

        _methodLogicMock
            .Setup(r => r.GetMethodById(parentMethod.Id))
            .Returns(parentMethod);

        _methodLogicMock
            .Setup(r => r.GetMethodById(childMethod.Id))
            .Returns(childMethod);

        _methodEntityValidatorMock
            .Setup(v => v.AssociateMethodsValidator(parentMethod, childMethod));

        MethodAssociationEntity? capturedAssociation = null;

        _methodLogicMock
            .Setup(r => r.CreateAssociation(It.IsAny<MethodAssociationEntity>()))
            .Callback<MethodAssociationEntity>(a => capturedAssociation = a);

        _methodLogicMock.Setup(r => r.SaveChanges());

        _methodEntityValidatorMock
            .Setup(v => v.InheritsFrom(It.IsAny<ClassEntity>(), It.IsAny<ClassEntity>()))
            .Returns(false);

        _methodEntityValidatorMock
            .Setup(v => v.ValidateFormOfInvokation(It.IsAny<MethodAssociationEntity>()));

        _service.AssociateMethod(parentMethod.Id.ToString(), childMethod.Id.ToString());

        capturedAssociation.Should().NotBeNull();
        capturedAssociation.InvocationType.Should().Be("this");
    }

    [TestMethod]
    public void AssociateMethodShouldSetInvokationTypeToBaseWhenParentClassInheritsFromChildClass()
    {
        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass"
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "DerivedClass",
            BaseClass = baseClass
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnTypeId = Guid.NewGuid()
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = derivedClass
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnTypeId = Guid.NewGuid()
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = baseClass
        };

        _methodLogicMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(childMethod));

        _methodLogicMock
            .Setup(r => r.GetMethodById(parentMethod.Id))
            .Returns(parentMethod);

        _methodLogicMock
            .Setup(r => r.GetMethodById(childMethod.Id))
            .Returns(childMethod);

        _methodEntityValidatorMock
            .Setup(v => v.AssociateMethodsValidator(parentMethod, childMethod));

        _methodEntityValidatorMock
            .Setup(v => v.InheritsFrom(derivedClass, baseClass))
            .Returns(true);

        MethodAssociationEntity? capturedAssociation = null;

        _methodLogicMock
            .Setup(r => r.CreateAssociation(It.IsAny<MethodAssociationEntity>()))
            .Callback<MethodAssociationEntity>(a => capturedAssociation = a);

        _methodEntityValidatorMock
            .Setup(v => v.ValidateFormOfInvokation(It.IsAny<MethodAssociationEntity>()));

        _methodLogicMock.Setup(r => r.SaveChanges());

        _service.AssociateMethod(parentMethod.Id.ToString(), childMethod.Id.ToString());

        capturedAssociation.Should().NotBeNull();
        capturedAssociation.InvocationType.Should().Be("base");
    }

    [TestMethod]
    public void AssociateMethodShouldSetAttributeInvokesWhenClassHasMatchingAttribute()
    {
        var invokedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "InvokedClass"
        };

        var attribute = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "miAtributo",
            DataTypeId = invokedClass.Id,
            DataType = invokedClass
        };

        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            Attributes = [attribute]
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentMethod",
            ReturnTypeId = Guid.NewGuid()
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildMethod",
            ReturnTypeId = Guid.NewGuid()
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = parentClass
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = invokedClass
        };

        _methodLogicMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(childMethod));

        _methodLogicMock
            .Setup(r => r.GetMethodById(parentMethod.Id))
            .Returns(parentMethod);

        _methodLogicMock
            .Setup(r => r.GetMethodById(childMethod.Id))
            .Returns(childMethod);

        _methodEntityValidatorMock
            .Setup(v => v.AssociateMethodsValidator(parentMethod, childMethod));

        _methodEntityValidatorMock
            .Setup(v => v.InheritsFrom(It.IsAny<ClassEntity>(), It.IsAny<ClassEntity>()))
            .Returns(false);

        MethodAssociationEntity? capturedAssociation = null;

        _methodLogicMock
            .Setup(r => r.CreateAssociation(It.IsAny<MethodAssociationEntity>()))
            .Callback<MethodAssociationEntity>(a => capturedAssociation = a);

        _methodEntityValidatorMock
            .Setup(v => v.ValidateFormOfInvokation(It.IsAny<MethodAssociationEntity>()));

        _methodLogicMock.Setup(r => r.SaveChanges());

        _service.AssociateMethod(parentMethod.Id.ToString(), childMethod.Id.ToString());

        capturedAssociation.Should().NotBeNull();
        capturedAssociation.AttributeInvokes.Should().Be(attribute);
        capturedAssociation.AttributeInvokesId.Should().Be(attribute.Id);
    }

    [TestMethod]
    public void AssociateMethodShouldSetParameterInvokesWhenMethodHasMatchingParameter()
    {
        var invokedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "InvokedClass"
        };

        var param = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "param1",
            DataTypeId = invokedClass.Id,
            DataType = invokedClass
        };

        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass"
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = [param]
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildMethod",
            ReturnTypeId = Guid.NewGuid(),
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = parentClass,
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = invokedClass
        };

        _methodLogicMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(childMethod));

        _methodLogicMock
            .Setup(r => r.GetMethodById(parentMethod.Id))
            .Returns(parentMethod);

        _methodLogicMock
            .Setup(r => r.GetMethodById(childMethod.Id))
            .Returns(childMethod);

        _methodEntityValidatorMock
            .Setup(v => v.AssociateMethodsValidator(parentMethod, childMethod));

        _methodEntityValidatorMock
            .Setup(v => v.InheritsFrom(It.IsAny<ClassEntity>(), It.IsAny<ClassEntity>()))
            .Returns(false);

        MethodAssociationEntity? capturedAssociation = null;

        _methodEntityValidatorMock
            .Setup(v => v.ValidateFormOfInvokation(It.IsAny<MethodAssociationEntity>()));

        _methodLogicMock
            .Setup(r => r.CreateAssociation(It.IsAny<MethodAssociationEntity>()))
            .Callback<MethodAssociationEntity>(a => capturedAssociation = a);

        _methodLogicMock.Setup(r => r.SaveChanges());

        _service.AssociateMethod(parentMethod.Id.ToString(), childMethod.Id.ToString());

        capturedAssociation.Should().NotBeNull();
        capturedAssociation.ParameterInvokes.Should().Be(param);
        capturedAssociation.ParameterInvokesId.Should().Be(param.Id);
    }

    [TestMethod]
    public void AssociateMethodShouldSetLocalVariableInvokesWhenMethodHasMatchingLocalVariable()
    {
        var invokedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "InvokedClass"
        };

        var localVar = new LocalVariableEntity
        {
            Id = Guid.NewGuid(),
            Name = "localVar",
            DataTypeId = invokedClass.Id,
            DataType = invokedClass
        };

        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass"
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentMethod",
            ReturnTypeId = Guid.NewGuid()
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildMethod",
            ReturnTypeId = Guid.NewGuid()
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = parentClass,
            LocalVariables = [localVar]
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = invokedClass
        };

        _methodLogicMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(childMethod));

        _methodLogicMock
            .Setup(r => r.GetMethodById(parentMethod.Id))
            .Returns(parentMethod);

        _methodLogicMock
            .Setup(r => r.GetMethodById(childMethod.Id))
            .Returns(childMethod);

        _methodEntityValidatorMock
            .Setup(v => v.AssociateMethodsValidator(parentMethod, childMethod));

        _methodEntityValidatorMock
            .Setup(v => v.InheritsFrom(It.IsAny<ClassEntity>(), It.IsAny<ClassEntity>()))
            .Returns(false);

        MethodAssociationEntity? capturedAssociation = null;

        _methodEntityValidatorMock
            .Setup(v => v.ValidateFormOfInvokation(It.IsAny<MethodAssociationEntity>()));

        _methodLogicMock
            .Setup(r => r.CreateAssociation(It.IsAny<MethodAssociationEntity>()))
            .Callback<MethodAssociationEntity>(a => capturedAssociation = a);

        _methodLogicMock.Setup(r => r.SaveChanges());

        _service.AssociateMethod(parentMethod.Id.ToString(), childMethod.Id.ToString());

        capturedAssociation.Should().NotBeNull();
        capturedAssociation.LocalVariableInvokes.Should().Be(localVar);
        capturedAssociation.LocalVariableInvokesId.Should().Be(localVar.Id);
    }
    #endregion

    #endregion
}
