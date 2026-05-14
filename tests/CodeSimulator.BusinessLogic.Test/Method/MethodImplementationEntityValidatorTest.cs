using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation.ValidatorFactory;
using CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Method;

[TestClass]
public sealed class MethodImplementationEntityValidatorTest
{
    private Mock<IMethodImplementationEntityRepository> _repositoryMock = null!;
    private Mock<IClassEntityRepository> _classRepositoryMock = null!;
    private Mock<IMethodSignatureEntityRepository> _methodSignatureRepositoryMock = null!;
    private MethodImplementationEntityValidator _validator = null!;
    private MethodInheritanceValidationFactory _factory = null!;

    [TestInitialize]
    public void Initialize()
    {
        _repositoryMock = new Mock<IMethodImplementationEntityRepository>(MockBehavior.Strict);
        _classRepositoryMock = new Mock<IClassEntityRepository>(MockBehavior.Strict);
        _methodSignatureRepositoryMock = new Mock<IMethodSignatureEntityRepository>(MockBehavior.Strict);

        var strategies = new IMethodInheritanceValidationStrategy[]
        {
            new RegularMethodValidationStrategy(_classRepositoryMock.Object),
            new VirtualMethodValidationStrategy(_classRepositoryMock.Object),
            new OverrideMethodValidationStrategy(_classRepositoryMock.Object),
            new SealedMethodValidationStrategy(_classRepositoryMock.Object),
            new AbstractMethodValidationStrategy(),
        };

        _factory = new MethodInheritanceValidationFactory(strategies);

        _validator = new MethodImplementationEntityValidator(
            _repositoryMock.Object,
            _classRepositoryMock.Object,
            _methodSignatureRepositoryMock.Object,
            _factory);
    }

    #region Success
    #region Create

    [TestMethod]
    public void CreateMethodValidationsShouldPassWhenAllValidationsSucceed()
    {
        var args = new CreateMethodImplementationEntityArgs("MyMethod", "Sealed", "int", "public", "instance");
        const string className = "MyClass";

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(false);

        var virtualMethodSignature = new MethodSignatureEntity
        {
            Name = "MyMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Int,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var virtualMethod = new MethodImplementationEntity
        {
            MethodSignature = virtualMethodSignature,
            InheritanceType = MethodInheritanceType.Virtual
        };

        var baseClass = new ClassEntity
        {
            Name = "BaseClass",
            MethodImplementations = [virtualMethod]
        };

        var classEntity = new ClassEntity
        {
            Name = "MyClass",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classRepositoryMock
            .Setup(r => r.GetClassByName("MyClass"))
            .Returns(classEntity);

        _classRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([]);

        _repositoryMock
            .Setup(r => r.GetAllMethodsWithParameters())
            .Returns([]);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods(className))
            .Returns(classEntity);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("BaseClass"))
            .Returns(baseClass);

        _validator.CreateMethodValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    public void CreateMethodValidationsShouldPassWhenNoSealedMethodWithoutParametersExists()
    {
        const string methodName = "DoSomething";
        const string className = "DerivedClass";

        var methodSignature = new MethodSignatureEntity
        {
            Name = methodName,
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [new ParameterEntity { Name = "x", DataType = PredefinedPrimitiveTypeEntities.Int }]
        };

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            BaseClassId = PredefinedClassEntities.Object.Id,
            BaseClass = PredefinedClassEntities.Object,
            MethodImplementations =
            [
                new MethodImplementationEntity
                {
                    MethodSignature = methodSignature,
                    MethodSignatureId = methodSignature.Id,
                    InheritanceType = MethodInheritanceType.Sealed
                }

            ]
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            BaseClassId = baseClass.Id,
            BaseClass = baseClass,
        };

        var allClasses = new List<ClassEntity> { baseClass, derivedClass };

        _classRepositoryMock
            .Setup(r => r.GetById(derivedClass.Id))
            .Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classRepositoryMock
            .Setup(r => r.GetClassByName(className))
            .Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns(allClasses);

        _repositoryMock
            .Setup(r => r.GetAllMethodsWithParameters())
            .Returns([]);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("DerivedClass"))
            .Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("BaseClass"))
            .Returns(baseClass);

        var args = new CreateMethodImplementationEntityArgs(methodName, "Regular", "int", "public", "instance");

        _validator.CreateMethodValidations(args, derivedClass.Id.ToString());
    }

    [TestMethod]
    public void CreateMethodValidationsShouldNotThrowWhenStaticAndNoInstanceInBase()
    {
        var baseClassId = Guid.NewGuid();
        var derivedClassId = Guid.NewGuid();

        var baseMethodSignature = new MethodSignatureEntity
        {
            Name = "Foo",
            Parameters = [],
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var baseMethod = new MethodImplementationEntity
        {
            MethodSignature = baseMethodSignature,
            InheritanceType = MethodInheritanceType.Regular,
            Scope = MemberScope.Instance
        };

        var baseClass = new ClassEntity
        {
            Id = baseClassId,
            Name = "Base",
            BaseClassId = PredefinedClassEntities.Object.Id,
            BaseClass = PredefinedClassEntities.Object,
            MethodImplementations = [baseMethod]
        };

        var derivedClass = new ClassEntity
        {
            Id = derivedClassId,
            Name = "Derived",
            BaseClassId = baseClassId,
            BaseClass = baseClass,
            MethodImplementations = []
        };

        var args = new CreateMethodImplementationEntityArgs(
            "Bar",
            "Regular",
            "void",
            "public",
            "static");

        _classRepositoryMock
            .Setup(r => r.GetById(derivedClassId))
            .Returns(derivedClass);
        _classRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classRepositoryMock
            .Setup(r => r.GetClassByName("Derived"))
            .Returns(derivedClass);

        _repositoryMock
            .Setup(r => r.GetAllMethodsWithParameters())
            .Returns([]);

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([baseClass, derivedClass]);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Derived"))
            .Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Base"))
            .Returns(baseClass);

        _validator.CreateMethodValidations(args, derivedClass.Id.ToString());
    }

    [TestMethod]
    public void CreateMethodValidationsShouldNotThrowWhenStaticAndNoBaseClassFound()
    {
        var derivedClassId = Guid.NewGuid();

        var derivedClass = new ClassEntity
        {
            Id = derivedClassId,
            Name = "Orphan",
            BaseClassId = PredefinedClassEntities.Object.Id,
            BaseClass = PredefinedClassEntities.Object
        };

        var args = new CreateMethodImplementationEntityArgs(
            "Baz",
            "Regular",
            "void",
            "public",
            "static");

        _classRepositoryMock
            .Setup(r => r.GetById(derivedClassId))
            .Returns(derivedClass);
        _classRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);
        _classRepositoryMock
            .Setup(r => r.GetClassByName("Orphan"))
            .Returns(derivedClass);
        _repositoryMock
            .Setup(r => r.GetAllMethodsWithParameters())
            .Returns([]);
        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([derivedClass]);
        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Orphan"))
            .Returns(derivedClass);
        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Object"))
            .Returns(PredefinedClassEntities.Object);

        _validator.CreateMethodValidations(args, derivedClass.Id.ToString());
    }

    [TestMethod]
    public void VirtualMethodShouldPassWhenNoConflictInHierarchy()
    {
        var args = new CreateMethodImplementationEntityArgs("Calculate", "Virtual", "int", "public", "instance");

        var methodSignature = new MethodSignatureEntity
        {
            Name = "Calculate1",
            ReturnType = PredefinedPrimitiveTypeEntities.Int,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var baseBaseClass = new ClassEntity
        {
            Name = "BaseBaseClass",
            MethodImplementations = [
                new MethodImplementationEntity
                {
                    MethodSignature = methodSignature,
                    InheritanceType = MethodInheritanceType.Regular
                }

            ]
        };

        var baseClass = new ClassEntity
        {
            Name = "BaseClass",
            BaseClass = baseBaseClass
        };

        var classEntity = new ClassEntity
        {
            Name = "DerivedClass",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetClassByName("BaseClass"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("BaseClass"))
            .Returns(baseClass);

        _factory.Validate(args, classEntity);
    }

    [TestMethod]
    public void AbstractMethodShouldPassWhenValid()
    {
        var args = new CreateMethodImplementationEntityArgs("Process", "Abstract", "void", "public", "instance");

        var classEntity = new ClassEntity
        {
            Name = "AbstractClass",
            Inheritance = ClassInheritanceType.Abstract
        };

        var strategy = new AbstractMethodValidationStrategy();

        strategy.Validate(args, classEntity);
    }

    [TestMethod]
    public void OverrideMethodShouldPassWhenBaseMethodIsVirtual()
    {
        var args = new CreateMethodImplementationEntityArgs("Run", "Override", "void", "public", "instance");

        var baseMethodSignature = new MethodSignatureEntity
        {
            Name = "Run",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var baseMethod = new MethodImplementationEntity
        {
            MethodSignature = baseMethodSignature,
            InheritanceType = MethodInheritanceType.Virtual
        };

        var baseClass = new ClassEntity
        {
            Name = "Base",
            MethodImplementations = [baseMethod]
        };

        var classEntity = new ClassEntity
        {
            Name = "Derived",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetClassByName("Base"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Base"))
            .Returns(baseClass);

        _factory.Validate(args, classEntity);
    }

    #endregion

    #region Associate
    [TestMethod]
    public void AssociateMethodsValidatorShouldPassWhenParentAndChildAreInSameClass()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "SharedClass",
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var parentSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod"
        };

        var parent = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentSignature,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular
        };

        var childSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod"
        };

        var child = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childSignature,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
            ChildAssociations = [],
            ParentAssociations = []
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate => predicate(parent) || predicate(child));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([classEntity]);

        _validator.AssociateMethodsValidator(parent, child);
    }

    [TestMethod]
    public void AssociateMethodsValidatorShouldPassWhenChildMethodBelongsToBaseClassOfParent()
    {
        var objectClass = PredefinedClassEntities.Object;

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Vehicle",
            BaseClass = objectClass,
            BaseClassId = objectClass.Id,
            Inheritance = ClassInheritanceType.Concrete
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Car",
            BaseClass = baseClass,
            BaseClassId = baseClass.Id,
            Inheritance = ClassInheritanceType.Concrete
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "StartEngine",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var parent = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            ClassAssociated = derivedClass,
            Access = Accessibility.Protected,
            InheritanceType = MethodInheritanceType.Regular
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "StartEngine",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var child = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            ClassAssociated = baseClass,
            Access = Accessibility.Protected,
            InheritanceType = MethodInheritanceType.Regular
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate => predicate(parent) || predicate(child));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([objectClass, baseClass, derivedClass]);

        _validator.AssociateMethodsValidator(parent, child);
    }

    [TestMethod]
    public void AssociateMethodsValidatorShouldPassWhenParentClassHasAttributeOfChildClass()
    {
        var childClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildClass"
        };

        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            Attributes =
            [
                new AttributeEntity
                {
                    Name = "childAttr",
                    DataType = childClass,
                    DataTypeId = childClass.Id
                }

            ]
        };

        var parentSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentSignature,
            ClassAssociated = parentClass,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular
        };

        var childSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childSignature,
            ClassAssociated = childClass,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate => predicate(parentMethod) || predicate(childMethod));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([parentClass, childClass]);

        _validator.AssociateMethodsValidator(parentMethod, childMethod);
    }

    [TestMethod]
    public void AssociateMethodsValidatorShouldPassWhenParentMethodHasParameterOfChildClass()
    {
        var childClass = new ClassEntity { Id = Guid.NewGuid(), Name = "ChildClass" };
        var parentClass = new ClassEntity { Id = Guid.NewGuid(), Name = "ParentClass", Attributes = [] };

        var parentSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Name = "param",
                    DataType = childClass,
                    DataTypeId = childClass.Id
                }

            ]
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociated = parentClass,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
            MethodSignature = parentSignature
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociated = childClass,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate => predicate(parentMethod) || predicate(childMethod));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([parentClass, childClass]);

        _validator.AssociateMethodsValidator(parentMethod, childMethod);
    }

    [TestMethod]
    public void AssociateMethodsValidatorShouldPassWhenParentMethodHasLocalVariableOfChildClass()
    {
        var childClass = new ClassEntity { Id = Guid.NewGuid(), Name = "ChildClass" };
        var parentClass = new ClassEntity { Id = Guid.NewGuid(), Name = "ParentClass", Attributes = [] };

        var parentSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod"
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentSignature,
            ClassAssociated = parentClass,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
            LocalVariables =
            [
                new LocalVariableEntity
                {
                    Name = "local",
                    DataType = childClass,
                    DataTypeId = childClass.Id
                }

            ],
            ChildAssociations = [],
            ParentAssociations = []
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociated = childClass,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate => predicate(parentMethod) || predicate(childMethod));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([parentClass, childClass]);

        _validator.AssociateMethodsValidator(parentMethod, childMethod);
    }

    [TestMethod]
    public void ValidateFormOfInvokationShouldPassWhenParentMethodIsInstanceAndInvocationTypeAttribute()
    {
        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass"
        };
        var childClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildClass"
        };

        var parent = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            Scope = MemberScope.Instance,
            ClassAssociated = parentClass,
            ClassAssociatedId = parentClass.Id,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
        };

        var child = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            Scope = MemberScope.Instance,
            ClassAssociated = childClass,
            ClassAssociatedId = childClass.Id,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
        };

        var attribute = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "attr",
            DataType = childClass,
            DataTypeId = childClass.Id,
            ClassAssociated = parentClass,
            ClassAssociatedId = parentClass.Id,
            Access = Accessibility.Public,
            Scope = MemberScope.Instance
        };

        var association = new MethodAssociationEntity
        {
            ParentMethodImplementation = parent,
            ParentMethodImplementationId = parent.Id,
            ChildMethodImplementation = child,
            ChildMethodImplementationId = child.Id,
            InvocationType = "attribute",
            AttributeInvokes = attribute,
            AttributeInvokesId = attribute.Id
        };

        _validator.ValidateFormOfInvokation(association);
    }

    [TestMethod]
    public void AssociateMethodsValidatorShouldNotThrowWhenAbstractMethodIsImplementedInSecondLevelSubclass()
    {
        var baseClass = new ClassEntity { Id = Guid.NewGuid(), Name = "BaseClass" };
        var intermediateClass = new ClassEntity { Id = Guid.NewGuid(), Name = "IntermediateClass", BaseClass = baseClass };
        var leafClass = new ClassEntity { Id = Guid.NewGuid(), Name = "LeafClass", BaseClass = intermediateClass };

        var abstractMethodSignature = new MethodSignatureEntity
        {
            Name = "Method",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var abstractMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = abstractMethodSignature,
            InheritanceType = MethodInheritanceType.Abstract,
            ClassAssociated = baseClass
        };

        var overrideMethodSignature = new MethodSignatureEntity
        {
            Name = "Method",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var overrideMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = overrideMethodSignature,
            InheritanceType = MethodInheritanceType.Override,
            ClassAssociated = leafClass
        };

        var callerMethodSignature = new MethodSignatureEntity
        {
            Name = "CallerMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var callerMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = callerMethodSignature,
            InheritanceType = MethodInheritanceType.Regular,
            ClassAssociated = leafClass
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([baseClass, intermediateClass, leafClass]);

        leafClass.MethodImplementations.Add(overrideMethod);

        _validator.AssociateMethodsValidator(callerMethod, abstractMethod);
    }
    #endregion

    #region Delete
    [TestMethod]
    public void DeleteMethodValidationsShouldPassWhenMethodIsValidForDeletion()
    {
        var methodId = Guid.NewGuid().ToString();

        var methodSignatureInterface = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethodInterface",
            ReturnType = PredefinedPrimitiveTypeEntities.Bool,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Bool.Id
        };

        var inheritedInterface = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestInterface",
            MethodSignatures = [methodSignatureInterface]
        };

        var classAssociated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            InheritedInterfaces = [inheritedInterface],
            MethodImplementations = []
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.Parse(methodId),
            MethodSignature = methodSignature,
            MethodSignatureId = methodSignature.Id,
            ClassAssociated = classAssociated,
            ClassAssociatedId = classAssociated.Id,
        };

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(method))))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(method.Id))
            .Returns(method);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetByIdWithParameters(method.MethodSignatureId))
            .Returns(methodSignature);

        _classRepositoryMock
            .Setup(r => r.GetClassByIdWithInheritedInterfacesAndSignatures(method.ClassAssociatedId))
            .Returns(classAssociated);

        _validator.DeleteMethodValidations(methodId);
    }

    [TestMethod]
    public void DeleteMethodValidationsShouldPassWhenMethodIsValidForDeletion2()
    {
        var methodId = Guid.NewGuid().ToString();

        var methodSignatureInterface = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Bool,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Bool.Id
        };

        var inheritedInterface = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestInterface",
            MethodSignatures = [methodSignatureInterface]
        };

        var classAssociated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            InheritedInterfaces = [inheritedInterface],
            MethodImplementations = []
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.Parse(methodId),
            MethodSignature = methodSignature,
            MethodSignatureId = methodSignature.Id,
            ClassAssociated = classAssociated,
            ClassAssociatedId = classAssociated.Id,
        };

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(method))))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(method.Id))
            .Returns(method);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetByIdWithParameters(method.MethodSignatureId))
            .Returns(methodSignature);

        _classRepositoryMock
            .Setup(r => r.GetClassByIdWithInheritedInterfacesAndSignatures(method.ClassAssociatedId))
            .Returns(classAssociated);

        _validator.DeleteMethodValidations(methodId);
    }

    [TestMethod]
    public void DeleteMethodValidationsShouldPassWhenMethodIsValidForDeletion3()
    {
        var methodId = Guid.NewGuid().ToString();

        var methodSignatureInterface = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Name = "param1",
                    DataType = PredefinedPrimitiveTypeEntities.Int,
                    DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id
                }

            ]
        };

        var inheritedInterface = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestInterface",
            MethodSignatures = [methodSignatureInterface]
        };

        var classAssociated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            InheritedInterfaces = [inheritedInterface],
            MethodImplementations = []
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.Parse(methodId),
            MethodSignature = methodSignature,
            MethodSignatureId = methodSignature.Id,
            ClassAssociated = classAssociated,
            ClassAssociatedId = classAssociated.Id,
        };

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(method))))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(method.Id))
            .Returns(method);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetByIdWithParameters(method.MethodSignatureId))
            .Returns(methodSignature);

        _classRepositoryMock
            .Setup(r => r.GetClassByIdWithInheritedInterfacesAndSignatures(method.ClassAssociatedId))
            .Returns(classAssociated);

        _validator.DeleteMethodValidations(methodId);
    }

    [TestMethod]
    public void DeleteMethodValidationsShouldPassWhenMethodIsValidForDeletion4()
    {
        var methodId = Guid.NewGuid().ToString();

        var methodSignatureInterface = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Name = "param1",
                    DataType = PredefinedPrimitiveTypeEntities.Int,
                    DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id
                }

            ]
        };

        var inheritedInterface = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestInterface",
            MethodSignatures = [methodSignatureInterface]
        };

        var classAssociated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            InheritedInterfaces = [inheritedInterface],
            MethodImplementations = []
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Name = "param1",
                    DataType = PredefinedPrimitiveTypeEntities.Bool,
                    DataTypeId = PredefinedPrimitiveTypeEntities.Bool.Id
                }

            ]
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.Parse(methodId),
            MethodSignature = methodSignature,
            MethodSignatureId = methodSignature.Id,
            ClassAssociated = classAssociated,
            ClassAssociatedId = classAssociated.Id,
        };

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(method))))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(method.Id))
            .Returns(method);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetByIdWithParameters(method.MethodSignatureId))
            .Returns(methodSignature);

        _classRepositoryMock
            .Setup(r => r.GetClassByIdWithInheritedInterfacesAndSignatures(method.ClassAssociatedId))
            .Returns(classAssociated);

        _validator.DeleteMethodValidations(methodId);
    }
    #endregion

    #region Parameter
    [TestMethod]
    public void EnsureNoSealedOverrideBySignatureShouldPassWhenBaseMethodIsNotSealed()
    {
        var intType = PredefinedPrimitiveTypeEntities.Int;

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "DerivedClass",
            BaseClassId = baseClass.Id
        };

        var baseMethodSignature = new MethodSignatureEntity
        {
            Name = "BaseMethod",
            ReturnTypeId = intType.Id,
            ReturnType = intType,
            Parameters = [new ParameterEntity { Name = "x", DataTypeId = intType.Id, DataType = intType }]
        };

        var baseMethod = new MethodImplementationEntity
        {
            MethodSignature = baseMethodSignature,
            MethodSignatureId = baseMethodSignature.Id,
            ClassAssociatedId = baseClass.Id,
            ClassAssociated = baseClass,
            InheritanceType = MethodInheritanceType.Regular
        };

        var methodInDerivedSignature = new MethodSignatureEntity
        {
            Name = "DerivedMethod",
            ReturnTypeId = intType.Id,
            ReturnType = intType
        };

        var methodInDerived = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodInDerivedSignature,
            MethodSignatureId = methodInDerivedSignature.Id,
            ClassAssociatedId = derivedClass.Id,
            ClassAssociated = derivedClass,
            InheritanceType = MethodInheritanceType.Regular
        };

        baseClass.MethodImplementations.Add(baseMethod);

        var allClasses = new List<ClassEntity> { baseClass, derivedClass };

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns(allClasses);

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(methodInDerived.Id))
            .Returns(methodInDerived);

        var newParam = new ParameterEntity { Name = "x", DataType = intType };

        _validator.CreateParameterValidations(newParam, methodInDerived.Id);
    }

    [TestMethod]
    public void EnsureNoSealedOverrideBySignatureShouldPassWhenParameterCountsDiffer()
    {
        var intType = PredefinedPrimitiveTypeEntities.Int;

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "DerivedClass",
            BaseClassId = baseClass.Id
        };

        var sealedMethodSignature = new MethodSignatureEntity
        {
            Name = "SealedMethod",
            ReturnTypeId = intType.Id,
            ReturnType = intType,
            Parameters =
            [
                new ParameterEntity { Name = "a", DataTypeId = intType.Id, DataType = intType },
                new ParameterEntity { Name = "b", DataTypeId = intType.Id, DataType = intType }
            ]
        };

        var sealedMethod = new MethodImplementationEntity
        {
            MethodSignature = sealedMethodSignature,
            ClassAssociatedId = baseClass.Id,
            ClassAssociated = baseClass,
            InheritanceType = MethodInheritanceType.Regular,
        };

        var methodInDerivedSignature = new MethodSignatureEntity
        {
            Name = "DerivedMethod",
            ReturnTypeId = intType.Id,
            ReturnType = intType
        };

        var methodInDerived = new MethodImplementationEntity
        {
            MethodSignature = methodInDerivedSignature,
            ClassAssociatedId = derivedClass.Id,
            ClassAssociated = derivedClass,
            InheritanceType = MethodInheritanceType.Regular
        };

        baseClass.MethodImplementations.Add(sealedMethod);

        var allClasses = new List<ClassEntity> { baseClass, derivedClass };

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns(allClasses);

        _repositoryMock
            .Setup(r => r.Exists(
                It.Is<Func<MethodImplementationEntity, bool>>(pred => pred(methodInDerived))))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(methodInDerived.Id))
            .Returns(methodInDerived);

        var newParam = new ParameterEntity { Name = "a", DataType = intType };

        _validator.CreateParameterValidations(newParam, methodInDerived.Id);
    }

    [TestMethod]
    public void EnsureOverrideMethodStillMatchesBaseShouldPassWhenMethodIsNotOverride()
    {
        var signature = new MethodSignatureEntity
        {
            Name = "TestMethod",
            Parameters = []
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            InheritanceType = MethodInheritanceType.Regular,
            ClassAssociated = new ClassEntity { Name = "DerivedClass" },
            MethodSignature = signature
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);
        _repositoryMock
            .Setup(r => r.GetMethodById(method.Id))
            .Returns(method);

        _classRepositoryMock
            .Setup(c => c.GetAllClassesWithAllMethodsAndParameters())
            .Returns([method.ClassAssociated]);

        var newParam = new ParameterEntity
        {
            Name = "a",
            DataType = PredefinedPrimitiveTypeEntities.Int,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        _validator.CreateParameterValidations(newParam, method.Id);
    }

    [TestMethod]
    public void EnsureOverrideMethodStillMatchesBaseShouldPassWhenSignatureMatchesBase()
    {
        const string methodName = "Run";

        var baseMethodSignature = new MethodSignatureEntity
        {
            Name = methodName,
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [
                new ParameterEntity { DataType = new PrimitiveTypeEntity { Name = "int" } }
            ]
        };

        var baseMethod = new MethodImplementationEntity
        {
            MethodSignature = baseMethodSignature,
            InheritanceType = MethodInheritanceType.Virtual
        };

        var baseClass = new ClassEntity
        {
            Name = "BaseClass",
            MethodImplementations = [baseMethod]
        };

        var derivedMethodSignature = new MethodSignatureEntity
        {
            Name = methodName,
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [
                new ParameterEntity { DataType = new PrimitiveTypeEntity { Name = "int" } }
            ]
        };

        var derivedMethod = new MethodImplementationEntity
        {
            MethodSignature = derivedMethodSignature,
            InheritanceType = MethodInheritanceType.Override,
            ClassAssociated = new ClassEntity
            {
                Name = "DerivedClass",
                BaseClass = baseClass
            }
        };

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([baseClass]);

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(derivedMethod.Id))
            .Returns(derivedMethod);

        var newParam = new ParameterEntity { Name = "a", DataType = PredefinedPrimitiveTypeEntities.Int };

        _validator.CreateParameterValidations(newParam, derivedMethod.Id);
    }

    #endregion
    #endregion

    #region Failure
    #region Create
    [TestMethod]
    [ExpectedException(typeof(EntityAlreadyExistsException))]
    public void CreateMethodValidationsShouldThrowWhenMethodAlreadyExistsInClass()
    {
        var classId = Guid.NewGuid();
        var classEntity = new ClassEntity { Id = classId, Name = "MyClass" };

        var methodName = "MyMethod";
        var args = new CreateMethodImplementationEntityArgs(methodName, "Sealed", "int", "public", "instance");

        var methodSignature = new MethodSignatureEntity
        {
            Name = methodName,
            ReturnType = PredefinedPrimitiveTypeEntities.Int,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        _classRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _classRepositoryMock
            .Setup(r => r.GetClassByName("MyClass"))
            .Returns(classEntity);

        _repositoryMock
            .Setup(r => r.GetAllMethodsWithParameters())
            .Returns([
                new MethodImplementationEntity
                {
                    MethodSignature = methodSignature,
                    ClassAssociatedId = classEntity.Id
                }

            ]);

        _validator.CreateMethodValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void CreateMethodValidationsShouldThrowWhenClassDoesNotExist()
    {
        var args = new CreateMethodImplementationEntityArgs("MyMethod", "Sealed", "int", "public", "instance");
        var classEntity = new ClassEntity { Id = Guid.NewGuid(), Name = "MyClass" };

        _classRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classRepositoryMock
            .Setup(x => x.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(false);

        _validator.CreateMethodValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateMethodValidationsShouldThrowWhenClassIsPredefined()
    {
        var args = new CreateMethodImplementationEntityArgs("MyMethod", "Sealed", "int", "public", "instance");
        var classEntity = PredefinedClassEntities.Object;

        _classRepositoryMock
            .Setup(r => r.GetById(classEntity.Id))
            .Returns(classEntity);

        _classRepositoryMock
            .Setup(x => x.Exists(It.IsAny<Func<ClassEntity, bool>>()))
            .Returns(true);

        _validator.CreateMethodValidations(args, classEntity.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void CreateMethodValidationsShouldThrowWhenOverridingSealedMethodByNameOnly()
    {
        var baseClassId = Guid.NewGuid();
        var derivedClassId = Guid.NewGuid();
        var returnTypeId = Guid.NewGuid();

        var returnType = PredefinedPrimitiveTypeEntities.Int;

        var baseClass = new ClassEntity
        {
            Id = baseClassId,
            Name = "BaseClass",
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var derivedClass = new ClassEntity
        {
            Id = derivedClassId,
            Name = "DerivedClass",
            BaseClassId = baseClassId,
            BaseClass = baseClass
        };

        var sealedMethodSignature = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnType = returnType,
            ReturnTypeId = returnTypeId
        };

        var sealedMethod = new MethodImplementationEntity
        {
            MethodSignature = sealedMethodSignature,
            ClassAssociatedId = baseClassId,
            ClassAssociated = baseClass,
            InheritanceType = MethodInheritanceType.Sealed,
            Access = Accessibility.Public
        };

        baseClass.MethodImplementations.Add(sealedMethod);

        var args = new CreateMethodImplementationEntityArgs("DoSomething", "Regular", "void", "public", "instance");

        var allClasses = new List<ClassEntity> { baseClass, derivedClass };

        _classRepositoryMock
            .Setup(r => r.GetById(derivedClassId))
            .Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByName("DerivedClass"))
            .Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("DerivedClass"))
            .Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("BaseClass"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns(allClasses);

        _classRepositoryMock.Setup(r =>
            r.Exists(It.IsAny<Func<ClassEntity, bool>>())).Returns(true);

        _repositoryMock
            .Setup(r => r.GetAllMethodsWithParameters())
            .Returns([]);

        _validator.CreateMethodValidations(args, derivedClass.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateMethodValidationsShouldThrowWhenStaticHidesInstanceBaseMethod()
    {
        var baseClassId = Guid.NewGuid();
        var derivedClassId = Guid.NewGuid();

        var baseClass = new ClassEntity
        {
            Id = baseClassId,
            Name = "BaseClass",
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var methodSignature = new MethodSignatureEntity
        {
            Name = "DoIt",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodSignature,
            ClassAssociatedId = baseClassId,
            ClassAssociated = baseClass,
            Scope = MemberScope.Instance,
            Access = Accessibility.Public
        };

        baseClass.MethodImplementations.Add(method);

        var derivedClass = new ClassEntity
        {
            Id = derivedClassId,
            Name = "DerivedClass",
            BaseClassId = baseClassId,
            BaseClass = baseClass
        };

        var args = new CreateMethodImplementationEntityArgs(
            name: "DoIt",
            inheritanceType: MethodInheritanceType.Regular.ToString(),
            returnTypeName: "void",
            access: "public",
            scope: "static");

        _classRepositoryMock.Setup(r => r.GetById(derivedClassId)).Returns(derivedClass);
        _classRepositoryMock.Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>())).Returns(true);
        _classRepositoryMock.Setup(r => r.GetClassByName("DerivedClass")).Returns(derivedClass);
        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([baseClass, derivedClass]);
        _repositoryMock
            .Setup(r => r.GetAllMethodsWithParameters())
            .Returns([]);

        _validator.CreateMethodValidations(args, derivedClass.Id.ToString());
    }

    #region ValidationsStrategy
    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void RegularMethodShouldFailWhenConflictIsInSecondLevelBaseClass()
    {
        var args = new CreateMethodImplementationEntityArgs("Execute", "Regular", "void", "public", "instance");

        var methodSignature = new MethodSignatureEntity
        {
            Name = "Execute",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var baseBaseClass = new ClassEntity
        {
            Name = "BaseBaseClass",
            MethodImplementations = [
                new MethodImplementationEntity
                {
                    MethodSignature = methodSignature,
                    InheritanceType = MethodInheritanceType.Virtual
                }

            ]
        };

        var baseClass = new ClassEntity
        {
            Name = "BaseClass",
            BaseClass = baseBaseClass
        };

        var classEntity = new ClassEntity
        {
            Name = "DerivedClass",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetClassByName("BaseClass"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("BaseClass"))
            .Returns(baseClass);

        _factory.Validate(args, classEntity);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void VirtualMethodShouldFailWhenConflictFoundInSecondLevelBaseClass()
    {
        var args = new CreateMethodImplementationEntityArgs("Calculate", "Virtual", "int", "public", "instance");

        var methodSignature = new MethodSignatureEntity
        {
            Name = "Calculate",
            ReturnType = PredefinedPrimitiveTypeEntities.Int,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var baseBaseClass = new ClassEntity
        {
            Name = "BaseBaseClass",
            MethodImplementations = [
                new MethodImplementationEntity
                {
                    MethodSignature = methodSignature,
                    InheritanceType = MethodInheritanceType.Sealed
                }

            ]
        };

        var baseClass = new ClassEntity
        {
            Name = "BaseClass",
            BaseClass = baseBaseClass
        };

        var classEntity = new ClassEntity
        {
            Name = "DerivedClass",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetClassByName("BaseClass"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("BaseClass"))
            .Returns(baseClass);

        _factory.Validate(args, classEntity);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void SealedMethodShouldFailWhenBaseMethodIsNotVirtualOrAbstract()
    {
        var args = new CreateMethodImplementationEntityArgs("Close", "Sealed", "void", "public", "instance");

        var baseMethodSignature = new MethodSignatureEntity
        {
            Name = "Close",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var baseMethod = new MethodImplementationEntity
        {
            MethodSignature = baseMethodSignature,
            InheritanceType = MethodInheritanceType.Regular
        };

        var baseClass = new ClassEntity
        {
            Name = "Base",
            MethodImplementations = [baseMethod]
        };

        var classEntity = new ClassEntity
        {
            Name = "Derived",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetClassByName("Base"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Base"))
            .Returns(baseClass);

        _factory.Validate(args, classEntity);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void SealedMethodShouldFailWhenNoBaseMethodExists()
    {
        var args = new CreateMethodImplementationEntityArgs("Finalize", "Sealed", "void", "public", "instance");

        var baseClass = new ClassEntity
        {
            Name = "Base"
        };

        var classEntity = new ClassEntity
        {
            Name = "Derived",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetClassByName("Base"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Base"))
            .Returns(baseClass);

        _factory.Validate(args, classEntity);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void AbstractMethodShouldFailWhenMethodIsStatic()
    {
        var args = new CreateMethodImplementationEntityArgs("Process", "Abstract", "void", "public", "static");

        var classEntity = new ClassEntity
        {
            Name = "AbstractClass",
            Inheritance = ClassInheritanceType.Abstract
        };

        var strategy = new AbstractMethodValidationStrategy();

        strategy.Validate(args, classEntity);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void OverrideMethodShouldFailWhenBaseMethodIsRegular()
    {
        var args = new CreateMethodImplementationEntityArgs("Print", "Override", "void", "public", "instance");

        var baseMethodSignature = new MethodSignatureEntity
        {
            Name = "Print",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var baseMethod = new MethodImplementationEntity
        {
            MethodSignature = baseMethodSignature,
            InheritanceType = MethodInheritanceType.Regular
        };

        var baseClass = new ClassEntity
        {
            Name = "Base",
            MethodImplementations = [baseMethod]
        };

        var classEntity = new ClassEntity
        {
            Name = "Derived",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetClassByName("Base"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Base"))
            .Returns(baseClass);

        _factory.Validate(args, classEntity);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void OverrideMethodShouldFailWhenNoBaseMethodExists()
    {
        var args = new CreateMethodImplementationEntityArgs("Compute", "Override", "int", "public", "instance");

        var baseMethodSignature = new MethodSignatureEntity
        {
            Name = "Compute2",
            ReturnType = PredefinedPrimitiveTypeEntities.Int,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var baseClass = new ClassEntity
        {
            Name = "Base",
            MethodImplementations = [
                new MethodImplementationEntity
                {
                    MethodSignature = baseMethodSignature,
                    InheritanceType = MethodInheritanceType.Virtual
                }

            ]
        };

        var classEntity = new ClassEntity
        {
            Name = "Derived",
            BaseClass = baseClass
        };

        _classRepositoryMock
            .Setup(r => r.GetClassByName("Base"))
            .Returns(baseClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("Base"))
            .Returns(baseClass);

        _factory.Validate(args, classEntity);
    }
    #endregion
    #endregion

    #region Association
    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void AssociateMethodsValidatorShouldThrowWhenAssociationCreatesCycle()
    {
        var classA = new ClassEntity { Id = Guid.NewGuid(), Name = "A" };
        var classB = new ClassEntity { Id = Guid.NewGuid(), Name = "B" };
        var classC = new ClassEntity { Id = Guid.NewGuid(), Name = "C" };

        var methodASignatureA = new MethodSignatureEntity
        {
            Name = "MethodA",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var methodA = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodASignatureA,
            ClassAssociated = classA,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var methodASignatureB = new MethodSignatureEntity
        {
            Name = "MethodB",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var methodB = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodASignatureB,
            ClassAssociated = classB,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var methodASignatureC = new MethodSignatureEntity
        {
            Name = "MethodC",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Name = "aParam",
                    DataType = classA,
                    DataTypeId = classA.Id
                }

            ]
        };

        var methodC = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodASignatureC,
            ClassAssociated = classC,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular
        };

        var ab = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementation = methodA,
            ParentMethodImplementationId = methodA.Id,
            ChildMethodImplementation = methodB,
            ChildMethodImplementationId = methodB.Id
        };

        var bc = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementation = methodB,
            ParentMethodImplementationId = methodB.Id,
            ChildMethodImplementation = methodC,
            ChildMethodImplementationId = methodC.Id
        };

        methodA.ChildAssociations.Add(ab);
        methodB.ParentAssociations.Add(ab);
        methodB.ChildAssociations.Add(bc);
        methodC.ParentAssociations.Add(bc);

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(methodA) || predicate(methodB) || predicate(methodC));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([classA, classB, classC]);

        _validator.AssociateMethodsValidator(methodC, methodA);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void AssociateMethodsValidatorShouldThrowWhenHasPathToRevisitsNode()
    {
        var methodASignature = new MethodSignatureEntity
        {
            Name = "MethodA",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var methodA = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodASignature,
        };

        var methodBSignature = new MethodSignatureEntity
        {
            Name = "MethodB",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var methodB = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodBSignature,
        };

        var classA = new ClassEntity { Id = Guid.NewGuid(), Name = "ClassA" };

        methodA.ClassAssociated = classA;
        methodB.ClassAssociated = classA;

        var ab = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementation = methodA,
            ParentMethodImplementationId = methodA.Id,
            ChildMethodImplementation = methodB,
            ChildMethodImplementationId = methodB.Id
        };

        var ba = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementation = methodB,
            ParentMethodImplementationId = methodB.Id,
            ChildMethodImplementation = methodA,
            ChildMethodImplementationId = methodA.Id
        };

        methodA.ChildAssociations = [ab];
        methodA.ParentAssociations = [ba];

        methodB.ChildAssociations = [ba];
        methodB.ParentAssociations = [ab];

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(methodA))))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(methodB))))
            .Returns(true);

        _validator.AssociateMethodsValidator(methodA, methodB);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AssociateMethodsValidatorShouldThrowWhenChildIsProtectedAndNotInTheSameOrDerivedClass()
    {
        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            BaseClass = PredefinedClassEntities.Object
        };

        var unrelatedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "UnrelatedClass",
            BaseClass = PredefinedClassEntities.Object
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Name = "param",
                    DataType = unrelatedClass,
                    DataTypeId = unrelatedClass.Id
                }

            ]
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            ClassAssociated = parentClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "UnrelatedMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            ClassAssociated = unrelatedClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Protected,
            ParentAssociations = [],
            ChildAssociations = []
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(childMethod));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([parentClass, unrelatedClass]);

        _validator.AssociateMethodsValidator(parentMethod, childMethod);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AssociateMethodsValidatorShouldThrowWhenChildIsProtectedAndParentIsNotInSameOrDerivedClass()
    {
        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            BaseClass = PredefinedClassEntities.Object
        };

        var unrelatedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "UnrelatedClass",
            BaseClass = PredefinedClassEntities.Object
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Name = "param",
                    DataType = unrelatedClass,
                    DataTypeId = unrelatedClass.Id
                }

            ]
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            ClassAssociated = parentClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        var unrelatedClassSignature = new MethodSignatureEntity
        {
            Name = "UnrelatedMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = unrelatedClassSignature,
            ClassAssociated = unrelatedClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Protected,
            ParentAssociations = [],
            ChildAssociations = []
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(childMethod));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([parentClass, unrelatedClass]);

        _validator.AssociateMethodsValidator(parentMethod, childMethod);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AssociateMethodsValidatorShouldThrowWhenMethodInvokesItself()
    {
        var classEntity = new ClassEntity { Id = Guid.NewGuid(), Name = "TestClass" };
        var sameId = Guid.NewGuid();

        var method1 = new MethodImplementationEntity
        {
            Id = sameId,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            ClassAssociated = classEntity,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var method2 = new MethodImplementationEntity
        {
            Id = sameId,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            ClassAssociated = classEntity,
            ParentAssociations = [],
            ChildAssociations = []
        };

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(method1))))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(method2))))
            .Returns(true);

        _validator.AssociateMethodsValidator(method1, method2);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void AssociateMethodsValidatorShouldThrowWhenMethodIsNotReachable()
    {
        var classA = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassA",
            Attributes = []
        };

        var classB = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassB",
            Attributes = []
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            ClassAssociated = classA,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            ClassAssociated = classB,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _validator.AssociateMethodsValidator(parentMethod, childMethod);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AssociateMethodsValidatorShouldThrowWhenChildIsPrivateAndInDifferentClass()
    {
        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            BaseClass = PredefinedClassEntities.Object
        };

        var childClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildClass",
            BaseClass = PredefinedClassEntities.Object
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters =
            [
                new ParameterEntity
                {
                    Name = "refToChild",
                    DataType = childClass,
                    DataTypeId = childClass.Id
                }

            ]
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            ClassAssociated = parentClass,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            ClassAssociated = childClass,
            Access = Accessibility.Private,
            InheritanceType = MethodInheritanceType.Regular,
            ParentAssociations = [],
            ChildAssociations = []
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate =>
                predicate(parentMethod) || predicate(childMethod));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([parentClass, childClass]);

        _validator.AssociateMethodsValidator(parentMethod, childMethod);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AssociateMethodsValidatorShouldThrowWhenStaticInvokesInstanceMember()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "SomeClass",
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var parent = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
            Scope = MemberScope.Static
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var child = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
            Scope = MemberScope.Instance,
            ChildAssociations = [],
            ParentAssociations = []
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns<Func<MethodImplementationEntity, bool>>(predicate => predicate(parent) || predicate(child));

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([classEntity]);

        _validator.AssociateMethodsValidator(parent, child);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ValidateFormOfInvokationShouldThrowWhenParentMethodIsStaticAndInvocationTypeIsAttribute()
    {
        var parentClassId = Guid.NewGuid();
        var parentClass = new ClassEntity
        {
            Id = parentClassId,
            Name = "ParentClass"
        };

        var childClassId = Guid.NewGuid();
        var childClass = new ClassEntity
        {
            Id = childClassId,
            Name = "ChildClass"
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var parent = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            Scope = MemberScope.Static,
            ClassAssociated = parentClass,
            ClassAssociatedId = parentClassId,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var child = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            Scope = MemberScope.Instance,
            ClassAssociated = childClass,
            ClassAssociatedId = childClassId,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular
        };

        var attribute = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "attr",
            DataType = childClass,
            DataTypeId = childClassId,
            ClassAssociated = parentClass,
            ClassAssociatedId = parentClassId,
            Access = Accessibility.Public,
            Scope = MemberScope.Instance
        };

        var association = new MethodAssociationEntity
        {
            ParentMethodImplementation = parent,
            ParentMethodImplementationId = parent.Id,
            ChildMethodImplementation = child,
            ChildMethodImplementationId = child.Id,
            InvocationType = "attribute",
            AttributeInvokes = attribute,
            AttributeInvokesId = attribute.Id
        };

        _validator.ValidateFormOfInvokation(association);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AssociateMethodsValidatorShouldThrowWhenAbstractMethodIsReachableButNotImplemented()
    {
        var baseClass = new ClassEntity { Id = Guid.NewGuid(), Name = "BaseClass" };
        var derivedClass = new ClassEntity { Id = Guid.NewGuid(), Name = "DerivedClass", BaseClass = baseClass };

        var abstaractMethodSignature = new MethodSignatureEntity
        {
            Name = "AbstractMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
        };

        var abstractMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = abstaractMethodSignature,
            InheritanceType = MethodInheritanceType.Abstract,
            ClassAssociated = baseClass
        };

        var callerMethodSignature = new MethodSignatureEntity
        {
            Name = "Method",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
        };

        var callerMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = callerMethodSignature,
            InheritanceType = MethodInheritanceType.Regular,
            ClassAssociated = derivedClass
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([baseClass, derivedClass]);

        _validator.AssociateMethodsValidator(callerMethod, abstractMethod);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AssociateMethodsValidatorShouldThrowWhenParentIsAbstract()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "SomeClass",
            BaseClass = PredefinedClassEntities.Object
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            InheritanceType = MethodInheritanceType.Abstract,
            ClassAssociated = classEntity
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            InheritanceType = MethodInheritanceType.Regular,
            ClassAssociated = classEntity
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _classRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([classEntity]);

        _validator.AssociateMethodsValidator(parentMethod, childMethod);
    }

    #region ValidateFormOfInvokation – static + this/base

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ValidateFormOfInvokationShouldThrowWhenStaticInvokesViaThis()
    {
        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var parent = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            Scope = MemberScope.Static
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var child = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            Scope = MemberScope.Instance
        };

        var association = new MethodAssociationEntity
        {
            ParentMethodImplementation = parent,
            ParentMethodImplementationId = parent.Id,
            ChildMethodImplementation = child,
            ChildMethodImplementationId = child.Id,
            InvocationType = "this"
        };

        _validator.ValidateFormOfInvokation(association);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ValidateFormOfInvokationShouldThrowWhenStaticInvokesViaBase()
    {
        var parentMethodSignature = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var parent = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = parentMethodSignature,
            Scope = MemberScope.Static
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var child = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = childMethodSignature,
            Scope = MemberScope.Instance
        };

        var association = new MethodAssociationEntity
        {
            ParentMethodImplementation = parent,
            ParentMethodImplementationId = parent.Id,
            ChildMethodImplementation = child,
            ChildMethodImplementationId = child.Id,
            InvocationType = "base"
        };

        _validator.ValidateFormOfInvokation(association);
    }

    #endregion

    #endregion

    #region Delete
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void DeleteMethodValidationsShouldThrowWhenMethodDoesNotExist()
    {
        var methodId = Guid.NewGuid().ToString();

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(false);

        _validator.DeleteMethodValidations(methodId);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteMethodValidationsShouldThrowWhenMethodIsAssociated()
    {
        var methodId = Guid.NewGuid();

        var methodSignature = new MethodSignatureEntity
        {
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var method = new MethodImplementationEntity
        {
            Id = methodId,
            MethodSignature = methodSignature,
            MethodSignatureId = methodSignature.Id,
            ParentAssociations =
            [
                new MethodAssociationEntity { Id = Guid.NewGuid() }
            ]
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(method.Id))
            .Returns(method);

        _validator.DeleteMethodValidations(methodId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void DeleteMethodValidationsShouldThrowWhenMethodImplementsInterfaceMethod()
    {
        var methodId = Guid.NewGuid();
        var returnType = PredefinedPrimitiveTypeEntities.Void;
        var parameterType = PredefinedPrimitiveTypeEntities.Int;

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "DoSomething",
            ReturnTypeId = returnType.Id,
            ReturnType = returnType,
            Parameters = [new ParameterEntity
            {
                Name = "value",
                DataTypeId = parameterType.Id,
                DataType = parameterType
            }

            ]
        };

        var method = new MethodImplementationEntity
        {
            Id = methodId,
            MethodSignature = methodSignature,
            MethodSignatureId = methodSignature.Id,
            ClassAssociatedId = Guid.NewGuid()
        };

        var interfaceMethod = new MethodSignatureEntity
        {
            Name = "DoSomething",
            ReturnTypeId = returnType.Id,
            ReturnType = returnType,
            Parameters = [new ParameterEntity
            {
                Name = "value",
                DataTypeId = parameterType.Id,
                DataType = parameterType
            }

            ]
        };

        var interfaceEntity = new InterfaceEntity
        {
            Name = "IMyInterface",
            MethodSignatures = [interfaceMethod]
        };

        var classEntity = new ClassEntity
        {
            Id = method.ClassAssociatedId,
            Name = "MyClass",
            InheritedInterfaces = [interfaceEntity]
        };

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(method.Id))
            .Returns(method);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetByIdWithParameters(methodSignature.Id))
            .Returns(methodSignature);

        _classRepositoryMock
            .Setup(r => r.GetClassByIdWithInheritedInterfacesAndSignatures(method.ClassAssociatedId))
            .Returns(classEntity);

        _validator.DeleteMethodValidations(methodId.ToString());
    }

    #endregion

    #region Parameter
    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void EnsureNoSealedOverrideBySignatureShouldThrowWhenMatchingSignatureFoundInBaseClass()
    {
        var intType = PredefinedPrimitiveTypeEntities.Int;

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "DerivedClass",
            BaseClassId = baseClass.Id
        };

        var sealedMethodSignature = new MethodSignatureEntity
        {
            Name = "Method",
            ReturnType = intType,
            ReturnTypeId = intType.Id,
            Parameters =
            [
                new ParameterEntity { Name = "x", DataTypeId = intType.Id, DataType = intType }
            ]
        };

        var sealedMethod = new MethodImplementationEntity
        {
            MethodSignature = sealedMethodSignature,
            ClassAssociatedId = baseClass.Id,
            ClassAssociated = baseClass,
            InheritanceType = MethodInheritanceType.Sealed,
        };

        var derivedMethodSignature = new MethodSignatureEntity
        {
            Name = "Method",
            ReturnType = intType,
            ReturnTypeId = intType.Id
        };

        var methodInDerived = new MethodImplementationEntity
        {
            MethodSignature = derivedMethodSignature,
            ClassAssociatedId = derivedClass.Id,
            ClassAssociated = derivedClass,
            InheritanceType = MethodInheritanceType.Regular
        };

        var paramToAdd = new ParameterEntity
        {
            Name = "x",
            DataTypeId = intType.Id,
            DataType = intType
        };

        baseClass.MethodImplementations.Add(sealedMethod);

        var allClasses = new List<ClassEntity> { baseClass, derivedClass };

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns(allClasses);

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(methodInDerived.Id))
            .Returns(methodInDerived);

        _validator.CreateParameterValidations(paramToAdd, methodInDerived.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void CreateMethodValidationsShouldThrowWhenSealedMethodExistsInBaseClass()
    {
        const string methodName = "DoSomething";
        const string className = "DerivedClass";

        var methodSignature = new MethodSignatureEntity
        {
            Name = methodName,
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            BaseClassId = PredefinedClassEntities.Object.Id,
            MethodImplementations =
            [
                new MethodImplementationEntity
                {
                    MethodSignature = methodSignature,
                    InheritanceType = MethodInheritanceType.Sealed,
                    Access = Accessibility.Public
                }

            ]
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = className,
            BaseClassId = baseClass.Id,
            BaseClass = baseClass
        };

        var allClasses = new List<ClassEntity> { baseClass, derivedClass };

        _classRepositoryMock
            .Setup(r => r.GetById(derivedClass.Id))
            .Returns(derivedClass);

        _classRepositoryMock.Setup(r => r.Exists(It.IsAny<Func<ClassEntity, bool>>())).Returns(true);

        _classRepositoryMock.Setup(r => r.GetClassByName(className)).Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns(allClasses);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods(className))
            .Returns(derivedClass);

        _classRepositoryMock
            .Setup(r => r.GetClassByNameWithMethods("BaseClass"))
            .Returns(baseClass);

        _repositoryMock
            .Setup(r => r.GetAllMethodsWithParameters())
            .Returns([]);

        var args = new CreateMethodImplementationEntityArgs(methodName, "Regular", "int", "public", "instance");

        _validator.CreateMethodValidations(args, derivedClass.Id.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void EnsureNoSealedOverrideBySignatureShouldThrowWhenMatchingSealedMethodInGrandparent()
    {
        var intType = PredefinedPrimitiveTypeEntities.Int;

        var grandparentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Grandparent",
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var parentClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Parent",
            BaseClassId = grandparentClass.Id
        };

        var childClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Child",
            BaseClassId = parentClass.Id
        };

        var sealedMethodSignature = new MethodSignatureEntity
        {
            Name = "Method",
            ReturnType = intType,
            ReturnTypeId = intType.Id,
            Parameters =
            [
            new ParameterEntity { Name = "x", DataTypeId = intType.Id, DataType = intType }
            ]
        };

        var sealedMethod = new MethodImplementationEntity
        {
            MethodSignature = sealedMethodSignature,
            MethodSignatureId = sealedMethodSignature.Id,
            ClassAssociatedId = grandparentClass.Id,
            ClassAssociated = grandparentClass,
            InheritanceType = MethodInheritanceType.Sealed
        };

        var methodSignatureInChild = new MethodSignatureEntity
        {
            Name = "Method",
            ReturnType = intType,
            ReturnTypeId = intType.Id
        };

        var methodInChild = new MethodImplementationEntity
        {
            MethodSignature = methodSignatureInChild,
            MethodSignatureId = methodSignatureInChild.Id,
            ClassAssociatedId = childClass.Id,
            ClassAssociated = childClass,
            InheritanceType = MethodInheritanceType.Regular
        };

        var paramToAdd = new ParameterEntity
        {
            Name = "x",
            DataTypeId = intType.Id,
            DataType = intType
        };

        grandparentClass.MethodImplementations.Add(sealedMethod);

        var allClasses = new List<ClassEntity> { grandparentClass, parentClass, childClass };

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns(allClasses);

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(methodInChild.Id))
            .Returns(methodInChild);

        _validator.CreateParameterValidations(paramToAdd, methodInChild.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void EnsureOverrideMethodStillMatchesBaseShouldFailWhenSignatureDiffersFromBase()
    {
        const string methodName = "Run";

        var baseMethodSignature = new MethodSignatureEntity
        {
            Name = methodName,
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [
                new ParameterEntity { DataType = new PrimitiveTypeEntity { Name = "string" } }
            ]
        };

        var baseMethod = new MethodImplementationEntity
        {
            MethodSignature = baseMethodSignature,
            InheritanceType = MethodInheritanceType.Virtual
        };

        var baseClass = new ClassEntity
        {
            Name = "BaseClass",
            MethodImplementations = [baseMethod]
        };

        var derivedMethodSignature = new MethodSignatureEntity
        {
            Name = "DifferentName",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [
                new ParameterEntity { DataType = new PrimitiveTypeEntity { Name = "int" } }
            ]
        };

        var derivedMethod = new MethodImplementationEntity
        {
            MethodSignature = derivedMethodSignature,
            InheritanceType = MethodInheritanceType.Override,
            ClassAssociated = new ClassEntity
            {
                Name = "DerivedClass",
                BaseClass = baseClass
            }
        };

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([baseClass]);

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(derivedMethod.Id))
            .Returns(derivedMethod);

        var paramToAdd = new ParameterEntity
        {
            Name = "newParam",
            DataType = PredefinedPrimitiveTypeEntities.Int,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        _validator.CreateParameterValidations(paramToAdd, derivedMethod.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void EnsureOverrideMethodStillMatchesBaseShouldFailWhenNoBaseMethodExists()
    {
        var methodSignature = new MethodSignatureEntity
        {
            Name = "Run",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var baseClass = new ClassEntity
        {
            Name = "BaseClass",
            MethodImplementations = [
                new MethodImplementationEntity
                {
                    MethodSignature = methodSignature,
                    InheritanceType = MethodInheritanceType.Virtual
                }

            ]
        };

        var derivedMethodSignature = new MethodSignatureEntity
        {
            Name = "Run2",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var derivedMethod = new MethodImplementationEntity
        {
            MethodSignature = derivedMethodSignature,
            InheritanceType = MethodInheritanceType.Override,
            ClassAssociated = new ClassEntity
            {
                Name = "DerivedClass",
                BaseClass = baseClass
            }
        };

        _classRepositoryMock
            .Setup(r => r.GetAllClassesWithAllMethodsAndParameters())
            .Returns([baseClass]);

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<MethodImplementationEntity, bool>>()))
            .Returns(true);

        _repositoryMock
            .Setup(r => r.GetMethodById(derivedMethod.Id))
            .Returns(derivedMethod);

        var paramToAdd = new ParameterEntity
        {
            Name = "newParam",
            DataType = PredefinedPrimitiveTypeEntities.Int,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        _validator.CreateParameterValidations(paramToAdd, derivedMethod.Id);
    }

    #endregion
    #endregion
}
