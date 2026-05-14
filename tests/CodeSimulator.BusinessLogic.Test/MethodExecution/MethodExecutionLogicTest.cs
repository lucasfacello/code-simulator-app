using Assembly.Abstractions;
using Assembly.Abstractions.Models;
using Assembly.Loader;
using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodExecution;
using CodeSimulator.BusinessLogic.MethodExecution.Default;
using CodeSimulator.BusinessLogic.MethodExecution.Entities;
using CodeSimulator.BusinessLogic.MethodExecution.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.MethodExecution;

[TestClass]
public class MethodExecutionLogicTest
{
    private Mock<IClassEntityLogic> _classLogicMock = null;
    private Mock<IMethodImplementationEntityLogic> _methodLogicMock = null;
    private Mock<IMethodExecutionValidator> _validatorMock = null;
    private Mock<IPluginLoader<IResponseTransformer>> _pluginLoaderMock = null!;
    private MethodExecutionLogic _service = null;

    [TestInitialize]
    public void Initialize()
    {
        _methodLogicMock = new Mock<IMethodImplementationEntityLogic>(MockBehavior.Strict);
        _classLogicMock = new Mock<IClassEntityLogic>(MockBehavior.Strict);
        _validatorMock = new Mock<IMethodExecutionValidator>(MockBehavior.Strict);
        _pluginLoaderMock = new Mock<IPluginLoader<IResponseTransformer>>(MockBehavior.Strict);
        _service = new MethodExecutionLogic(_classLogicMock.Object,
            _methodLogicMock.Object, _validatorMock.Object, _pluginLoaderMock.Object);
    }

    #region Execute

    [TestMethod]
    public void ExecuteShouldInvokePluginTransformerWithCorrectDtoAndReturnTransformResult()
    {
        var classId = Guid.NewGuid();
        var classEntity = new ClassEntity
        {
            Id = classId,
            Name = "TestClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = []
        };

        var methodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = classId,
            ClassAssociated = classEntity,
            InheritanceType = MethodInheritanceType.Abstract,
            Access = Accessibility.Public,
            ParentAssociations = [],
            ChildAssociations = []
        };

        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(classId.ToString()))
            .Returns(classEntity);

        _methodLogicMock
            .Setup(m => m.GetMethodById(methodEntity.Id.ToString()))
            .Returns(methodEntity);

        _validatorMock
            .Setup(v => v.ExecuteValidations(methodEntity, classEntity, classEntity));

        _validatorMock
            .Setup(v => v.ValidateParameterInstances(methodEntity, It.IsAny<List<ExecuteParameterInstance>>()));

        const string pluginName = "FakePlugin";
        var fakeTransformer = new Mock<IResponseTransformer>(MockBehavior.Strict);
        fakeTransformer.SetupGet(t => t.Name).Returns(pluginName);
        fakeTransformer.SetupGet(t => t.ContentType).Returns("application/fake");

        fakeTransformer
            .Setup(t => t.Transform(It.Is<ExecuteResultDto>(dto =>
                dto.ClassReferenceName == "TestClass" &&
                dto.MethodName == "TestMethod" &&
                dto.ClassWithMethodImplementationName == "TestClass" &&
                dto.Call.Count == 0)))
            .Returns("TRANSFORMED_OK");

        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", pluginName))
            .Returns(fakeTransformer.Object);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: classId.ToString(),
            objectTypeId: classId.ToString(),
            methodId: methodEntity.Id.ToString(),
            pluginName: pluginName);

        var result = _service.Execute(args);

        result.TransformationResult
            .Should().Be("TRANSFORMED_OK");
        result.ContentType
            .Should().Be("application/fake");
    }

    [TestMethod]
    public void ExecuteShouldAssignParameterInstanceTypeAndDisplayItCorrectly()
    {
        var parameterId = Guid.NewGuid();

        var animal = new ClassEntity { Id = Guid.NewGuid(), Name = "Animal" };
        var perro = new ClassEntity { Id = Guid.NewGuid(), Name = "Perro", BaseClass = animal };

        var parameter = new ParameterEntity
        {
            Id = parameterId,
            Name = "param1",
            DataTypeId = animal.Id,
            DataType = animal
        };

        var signature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "MakeSound",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = [parameter]
        };

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Zoo",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            MethodImplementations = []
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = signature.Id,
            MethodSignature = signature,
            ClassAssociated = classEntity,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            Scope = MemberScope.Instance,
            ParentAssociations = [],
            ChildAssociations = []
        };
        classEntity.MethodImplementations.Add(method);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: classEntity.Id.ToString(),
            objectTypeId: classEntity.Id.ToString(),
            methodId: method.Id.ToString(),
            pluginName: null,
            parameterInstances:
            [
                new ExecuteParameterInstance
                {
                    ParameterId = parameterId.ToString(),
                    InstantiatedTypeName = "Perro"
                }

            ]);

        _methodLogicMock
            .Setup(m => m.GetMethodById(method.Id.ToString()))
            .Returns(method);

        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(classEntity.Id.ToString()))
            .Returns(classEntity);

        _classLogicMock
            .Setup(c => c.GetClassByName("Perro"))
            .Returns(perro);

        _validatorMock
            .Setup(v => v.ExecuteValidations(method, classEntity, classEntity));

        _validatorMock
            .Setup(v => v.ValidateParameterInstances(method, args.ParameterInstances));

        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());

        var result = _service.Execute(args);

        var lines = result.TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        var expected = new List<string>
        {
            "Zoo.MakeSound(Perro param1) -> Zoo.MakeSound(Perro param1)"
        };

        lines.Should().Contain(expected);
        result.ContentType.Should().Be("text/plain");
    }

    [TestMethod]
    public void ExecuteShouldReturnCallChainUsingReferenceWhenObjectDoesNotImplementMethod()
    {
        var methodId = Guid.NewGuid();

        var referenceClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ReferenceClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = [],
            MethodImplementations = []
        };

        var objectClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ObjectClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = [],
            MethodImplementations = []
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = []
        };

        var methodEntity = new MethodImplementationEntity
        {
            Id = methodId,
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = referenceClass.Id,
            ClassAssociated = referenceClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            ParentAssociations = [],
            ChildAssociations = []
        };
        referenceClass.MethodImplementations.Add(methodEntity);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: referenceClass.Id.ToString(),
            objectTypeId: objectClass.Id.ToString(),
            methodId: methodId.ToString(),
            pluginName: null);

        _methodLogicMock
            .Setup(m => m.GetMethodById(methodEntity.Id.ToString()))
            .Returns(methodEntity);
        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(referenceClass.Id.ToString()))
            .Returns(referenceClass);
        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(objectClass.Id.ToString()))
            .Returns(objectClass);
        _validatorMock
            .Setup(v => v.ExecuteValidations(
                It.IsAny<MethodImplementationEntity>(),
                It.IsAny<ClassEntity>(),
                It.IsAny<ClassEntity>()));
        _validatorMock
            .Setup(v => v.ValidateParameterInstances(methodEntity, It.IsAny<List<ExecuteParameterInstance>>()));

        var result = _service.Execute(args);

        result.ContentType
            .Should().NotBeNull();
        result.TransformationResult
            .Should().Be("ReferenceClass.TestMethod() -> ReferenceClass.TestMethod()");
    }

    [TestMethod]
    public void ExecuteShouldReturnExpectedTraceForOneLevelOfThisAssociation()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "MyClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = [],
            MethodImplementations = []
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Parent",
            ReturnTypeId = Guid.NewGuid()
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = classEntity,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Child",
            ReturnTypeId = Guid.NewGuid()
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = classEntity,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var association = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementationId = parentMethod.Id,
            ParentMethodImplementation = parentMethod,
            ChildMethodImplementationId = childMethod.Id,
            ChildMethodImplementation = childMethod,
            InvocationType = "this"
        };
        parentMethod.ChildAssociations.Add(association);

        classEntity.MethodImplementations.Add(parentMethod);
        classEntity.MethodImplementations.Add(childMethod);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: classEntity.Id.ToString(),
            objectTypeId: classEntity.Id.ToString(),
            methodId: parentMethod.Id.ToString(),
            pluginName: null);

        _methodLogicMock
            .Setup(m => m.GetMethodById(parentMethod.Id.ToString()))
            .Returns(parentMethod);
        _methodLogicMock
            .Setup(m => m.GetMethodById(childMethod.Id.ToString()))
            .Returns(childMethod);
        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(classEntity.Id.ToString()))
            .Returns(classEntity);
        _validatorMock
            .Setup(v => v.ExecuteValidations(
                It.IsAny<MethodImplementationEntity>(),
                It.IsAny<ClassEntity>(),
                It.IsAny<ClassEntity>()));
        _validatorMock
            .Setup(v => v.ValidateParameterInstances(It.IsAny<MethodImplementationEntity>(), It.IsAny<List<ExecuteParameterInstance>>()));
        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());

        TransformResult result = _service.Execute(args);

        var lines = result
            .TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        var expected = new List<string>
        {
            "MyClass.Parent() -> MyClass.Parent()",
            "    this.Child() -> MyClass.Child()"
        };

        lines
            .Should().BeEquivalentTo(expected, o => o.WithStrictOrdering());

        result.ContentType
            .Should().Be("text/plain");
    }

    [TestMethod]
    public void ExecuteShouldReturnExpectedTraceForOneLevelOfBaseAssociation()
    {
        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            Inheritance = ClassInheritanceType.Concrete,
            Attributes = [],
            MethodImplementations = []
        };

        var childClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = baseClass,
            Attributes = [],
            MethodImplementations = []
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Parent",
            ReturnTypeId = Guid.NewGuid()
        };
        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = childClass,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Child",
            ReturnTypeId = Guid.NewGuid()
        };
        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = baseClass,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var association = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementationId = parentMethod.Id,
            ParentMethodImplementation = parentMethod,
            ChildMethodImplementationId = childMethod.Id,
            ChildMethodImplementation = childMethod,
            InvocationType = "base"
        };
        parentMethod.ChildAssociations.Add(association);

        baseClass.MethodImplementations.Add(childMethod);
        childClass.MethodImplementations.Add(parentMethod);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: childClass.Id.ToString(),
            objectTypeId: childClass.Id.ToString(),
            methodId: parentMethod.Id.ToString(),
            pluginName: null);

        _methodLogicMock
            .Setup(m => m.GetMethodById(parentMethod.Id.ToString()))
            .Returns(parentMethod);
        _methodLogicMock
            .Setup(m => m.GetMethodById(childMethod.Id.ToString()))
            .Returns(childMethod);

        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(childClass.Id.ToString()))
            .Returns(childClass);
        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(baseClass.Id.ToString()))
            .Returns(baseClass);
        _classLogicMock
            .Setup(c => c.GetAll())
            .Returns([childClass, baseClass]);

        _validatorMock
            .Setup(v => v.ExecuteValidations(
                It.IsAny<MethodImplementationEntity>(),
                It.IsAny<ClassEntity>(),
                It.IsAny<ClassEntity>()));
        _validatorMock
            .Setup(v => v.ValidateParameterInstances(It.IsAny<MethodImplementationEntity>(), It.IsAny<List<ExecuteParameterInstance>>()));

        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());

        TransformResult result = _service.Execute(args);

        var lines = result.TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        var expected = new List<string>
        {
            "ChildClass.Parent() -> ChildClass.Parent()",
            "    base.Child() -> BaseClass.Child()"
        };

        lines
            .Should().BeEquivalentTo(expected, o => o.WithStrictOrdering());

        result.ContentType
            .Should().Be("text/plain");
    }

    [TestMethod]
    public void ExecuteShouldReturnExpectedTraceForOneLevelOfAttributeAssociation()
    {
        var calledClass = CreateClass("CalledClass");
        var callerClass = CreateClass("CallerClass");

        var attribute = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "attributeName",
            DataTypeId = calledClass.Id,
            DataType = calledClass
        };
        callerClass.Attributes.Add(attribute);

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = []
        };
        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = callerClass,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = []
        };
        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = calledClass,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var association = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementationId = parentMethod.Id,
            ParentMethodImplementation = parentMethod,
            ChildMethodImplementationId = childMethod.Id,
            ChildMethodImplementation = childMethod,
            AttributeInvokesId = attribute.Id,
            AttributeInvokes = attribute,
            CreatedAt = DateTime.Now
        };
        parentMethod.ChildAssociations.Add(association);

        callerClass.MethodImplementations.Add(parentMethod);
        calledClass.MethodImplementations.Add(childMethod);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: callerClass.Id.ToString(),
            objectTypeId: callerClass.Id.ToString(),
            methodId: parentMethod.Id.ToString(),
            pluginName: null);

        _methodLogicMock
            .Setup(m => m.GetMethodById(parentMethod.Id.ToString()))
            .Returns(parentMethod);
        _methodLogicMock
            .Setup(m => m.GetMethodById(childMethod.Id.ToString()))
            .Returns(childMethod);

        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(callerClass.Id.ToString()))
            .Returns(callerClass);
        _classLogicMock
            .Setup(c => c.GetAll())
            .Returns([callerClass, calledClass]);

        _validatorMock
            .Setup(v => v.ExecuteValidations(
                It.IsAny<MethodImplementationEntity>(),
                It.IsAny<ClassEntity>(),
                It.IsAny<ClassEntity>()));
        _validatorMock
            .Setup(v => v.ValidateParameterInstances(It.IsAny<MethodImplementationEntity>(), It.IsAny<List<ExecuteParameterInstance>>()));

        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());

        TransformResult result = _service.Execute(args);

        var lines = result.TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        var expected = new List<string>
        {
            "CallerClass.ParentMethod() -> CallerClass.ParentMethod()",
            "    attributeName.ChildMethod() -> CalledClass.ChildMethod()"
        };

        lines
            .Should().BeEquivalentTo(expected, o => o.WithStrictOrdering());

        result.ContentType
            .Should().Be("text/plain");
    }

    [TestMethod]
    public void ExecuteShouldReturnExpectedTraceForOneLevelOfParameterAssociation()
    {
        var calledClass = CreateClass("CalledClass");
        var callerClass = CreateClass("CallerClass");

        var parameter = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "paramName",
            DataTypeId = calledClass.Id,
            DataType = calledClass,
            InstantiatedType = calledClass
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = [parameter]
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = callerClass,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = []
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = calledClass,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var association = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementationId = parentMethod.Id,
            ParentMethodImplementation = parentMethod,
            ChildMethodImplementationId = childMethod.Id,
            ChildMethodImplementation = childMethod,
            ParameterInvokesId = parameter.Id,
            ParameterInvokes = parameter,
            CreatedAt = DateTime.Now
        };
        parentMethod.ChildAssociations.Add(association);

        callerClass.MethodImplementations.Add(parentMethod);
        calledClass.MethodImplementations.Add(childMethod);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: callerClass.Id.ToString(),
            objectTypeId: callerClass.Id.ToString(),
            methodId: parentMethod.Id.ToString(),
            pluginName: null);

        _methodLogicMock
            .Setup(m => m.GetMethodById(parentMethod.Id.ToString()))
            .Returns(parentMethod);
        _methodLogicMock
            .Setup(m => m.GetMethodById(childMethod.Id.ToString()))
            .Returns(childMethod);

        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(callerClass.Id.ToString()))
            .Returns(callerClass);
        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(calledClass.Id.ToString()))
            .Returns(calledClass);
        _classLogicMock
            .Setup(c => c.GetAll())
            .Returns([callerClass, calledClass]);

        _validatorMock
            .Setup(v => v.ExecuteValidations(
                It.IsAny<MethodImplementationEntity>(),
                It.IsAny<ClassEntity>(),
                It.IsAny<ClassEntity>()));
        _validatorMock
            .Setup(v => v.ValidateParameterInstances(It.IsAny<MethodImplementationEntity>(), It.IsAny<List<ExecuteParameterInstance>>()));

        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());

        var result = _service.Execute(args);

        var lines = result.TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        var expected = new List<string>
        {
            "CallerClass.ParentMethod(CalledClass paramName) -> CallerClass.ParentMethod(CalledClass paramName)",
            "    paramName.ChildMethod() -> CalledClass.ChildMethod()"
        };

        lines.Should().BeEquivalentTo(expected, o => o.WithStrictOrdering());
        result.ContentType.Should().Be("text/plain");
    }

    [TestMethod]
    public void ExecuteShouldReturnExpectedTraceForOneLevelOfLocalVariableAssociation()
    {
        var calledClass = CreateClass("CalledClass");
        var callerClass = CreateClass("CallerClass");

        var localVariable = new LocalVariableEntity
        {
            Id = Guid.NewGuid(),
            Name = "localVar",
            DataType = calledClass,
            DataTypeId = calledClass.Id
        };

        var parentSig = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = []
        };

        var childSig = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = []
        };

        var parentMethod = CreateMethod("ParentMethod", callerClass, parentSig, [localVariable]);
        var childMethod = CreateMethod("ChildMethod", calledClass, childSig);

        var association = CreateMethodAssociation(parentMethod, childMethod, localVariable);
        parentMethod.ChildAssociations.Add(association);

        callerClass.MethodImplementations.Add(parentMethod);
        calledClass.MethodImplementations.Add(childMethod);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: callerClass.Id.ToString(),
            objectTypeId: callerClass.Id.ToString(),
            methodId: parentMethod.Id.ToString(),
            pluginName: null);

        SetupMocks(parentMethod, childMethod, callerClass, calledClass);

        var result = _service.Execute(args);

        var lines = result.TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        var expected = new List<string>
        {
            "CallerClass.ParentMethod() -> CallerClass.ParentMethod()",
            "    localVar.ChildMethod() -> CalledClass.ChildMethod()"
        };

        lines.Should().BeEquivalentTo(expected, o => o.WithStrictOrdering());
        result.ContentType.Should().Be("text/plain");
    }

    private static ClassEntity CreateClass(string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            Inheritance = ClassInheritanceType.Concrete,
            Attributes = [],
            MethodImplementations = []
        };

    private static MethodImplementationEntity CreateMethod(
        string name,
        ClassEntity associatedClass,
        MethodSignatureEntity sig,
        List<LocalVariableEntity>? localVars = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = sig.Id,
            MethodSignature = sig,
            ClassAssociated = associatedClass,
            LocalVariables = localVars ?? [],
            ParentAssociations = [],
            ChildAssociations = []
        };

    private static MethodAssociationEntity CreateMethodAssociation(
        MethodImplementationEntity parent,
        MethodImplementationEntity child,
        LocalVariableEntity invokedVar) =>
        new()
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementationId = parent.Id,
            ParentMethodImplementation = parent,
            ChildMethodImplementationId = child.Id,
            ChildMethodImplementation = child,
            LocalVariableInvokesId = invokedVar.Id,
            LocalVariableInvokes = invokedVar,
            CreatedAt = DateTime.UtcNow
        };

    private void SetupMocks(MethodImplementationEntity parent, MethodImplementationEntity child, ClassEntity caller, ClassEntity called)
    {
        _methodLogicMock
            .Setup(m => m.GetMethodById(parent.Id.ToString()))
            .Returns(parent);

        _methodLogicMock
            .Setup(m => m.GetMethodById(child.Id.ToString()))
            .Returns(child);

        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(caller.Id.ToString()))
            .Returns(caller);

        _classLogicMock
            .Setup(c => c.GetAll())
            .Returns([caller, called]);

        _validatorMock
            .Setup(v => v.ExecuteValidations(
                It.IsAny<MethodImplementationEntity>(),
                It.IsAny<ClassEntity>(),
                It.IsAny<ClassEntity>()));

        _validatorMock
            .Setup(v => v.ValidateParameterInstances(It.IsAny<MethodImplementationEntity>(), It.IsAny<List<ExecuteParameterInstance>>()));

        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());
    }

    [TestMethod]
    public void ExecuteShouldIncludeParametersInRecursiveCall()
    {
        var parentClass = CreateClass("MainClass");
        var childClass = CreateClass("ChildClass");

        var parameter = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "arg",
            DataType = PredefinedClassEntities.String,
            DataTypeId = PredefinedClassEntities.String.Id,
            InstantiatedType = PredefinedClassEntities.String
        };

        var childMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = [parameter]
        };

        var childMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = childMethodSignature.Id,
            MethodSignature = childMethodSignature,
            ClassAssociated = childClass,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var parentMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ParentMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = []
        };

        var parentMethod = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = parentMethodSignature.Id,
            MethodSignature = parentMethodSignature,
            ClassAssociated = parentClass,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var assoc = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementationId = parentMethod.Id,
            ParentMethodImplementation = parentMethod,
            ChildMethodImplementationId = childMethod.Id,
            ChildMethodImplementation = childMethod,
            InvocationType = "this",
            CreatedAt = DateTime.Now
        };
        parentMethod.ChildAssociations.Add(assoc);

        parentClass.MethodImplementations.Add(parentMethod);
        childClass.MethodImplementations.Add(childMethod);

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: parentClass.Id.ToString(),
            objectTypeId: parentClass.Id.ToString(),
            methodId: parentMethod.Id.ToString(),
            pluginName: null);

        _methodLogicMock
            .Setup(m => m.GetMethodById(parentMethod.Id.ToString()))
            .Returns(parentMethod);
        _methodLogicMock
            .Setup(m => m.GetMethodById(childMethod.Id.ToString()))
            .Returns(childMethod);

        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(parentClass.Id.ToString()))
            .Returns(parentClass);
        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(childClass.Id.ToString()))
            .Returns(childClass);
        _classLogicMock
            .Setup(c => c.GetAll())
            .Returns([parentClass, childClass]);

        _validatorMock
            .Setup(v => v.ExecuteValidations(
                It.IsAny<MethodImplementationEntity>(),
                It.IsAny<ClassEntity>(),
                It.IsAny<ClassEntity>()));
        _validatorMock
            .Setup(v => v.ValidateParameterInstances(It.IsAny<MethodImplementationEntity>(), It.IsAny<List<ExecuteParameterInstance>>()));

        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());

        var result = _service.Execute(args);

        var lines = result.TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        var expected = new List<string>
        {
            "MainClass.ParentMethod() -> MainClass.ParentMethod()",
            "    this.ChildMethod(String arg) -> ChildClass.ChildMethod(String arg)"
        };

        lines.Should().BeEquivalentTo(expected, o => o.WithStrictOrdering());
        result.ContentType.Should().Be("text/plain");
    }

    [TestMethod]
    public void ExecuteMethodShouldReturnExecutionTraceWithParameters()
    {
        var args = Arrange_ParameterInvocation_Test(out var expectedLine);

        var result = _service.Execute(args);

        var lines = result
            .TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

        lines
            .Should().ContainSingle()
            .Which.Should().Be(expectedLine);

        result.ContentType
            .Should().Be("text/plain");
    }

    [TestMethod]
    public void ExecuteShouldResolveValidarCredencialesOverrideFromAutenticadorPassword()
    {
        var classUsuario = CreateClass("Usuario");
        var classAutenticador = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Autenticador",
            Inheritance = ClassInheritanceType.Abstract
        };
        var classAutenticadorPassword = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "AutenticadorPassword",
            Inheritance = ClassInheritanceType.Sealed,
            BaseClass = classAutenticador
        };

        var paramUsuario = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "usuario",
            DataType = classUsuario,
            DataTypeId = classUsuario.Id,
            InstantiatedType = classUsuario
        };
        var validateMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Validar",
            ReturnTypeId = Guid.NewGuid()
        };
        var methodValidar = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = validateMethodSignature.Id,
            MethodSignature = validateMethodSignature,
            ClassAssociated = classUsuario
        };
        classUsuario.MethodImplementations.Add(methodValidar);

        var credentialValidatorMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ValidarCredenciales",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = [paramUsuario]
        };
        var methodValidarCredencialesAbstract = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = credentialValidatorMethodSignature.Id,
            MethodSignature = credentialValidatorMethodSignature,
            ClassAssociated = classAutenticador,
            InheritanceType = MethodInheritanceType.Abstract,
            ParentAssociations = [],
            ChildAssociations = []
        };
        classAutenticador.MethodImplementations.Add(methodValidarCredencialesAbstract);

        var credentialValidatorOverrideMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "ValidarCredenciales",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = [paramUsuario]
        };
        var methodValidarCredencialesOverride = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = credentialValidatorOverrideMethodSignature.Id,
            MethodSignature = credentialValidatorOverrideMethodSignature,
            ClassAssociated = classAutenticadorPassword,
            InheritanceType = MethodInheritanceType.Sealed
        };
        classAutenticadorPassword.MethodImplementations.Add(methodValidarCredencialesOverride);

        var assocToUsuarioValidar = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementation = methodValidarCredencialesOverride,
            ChildMethodImplementation = methodValidar,
            ParentMethodImplementationId = methodValidarCredencialesOverride.Id,
            ChildMethodImplementationId = methodValidar.Id,
            InvocationType = "parameter",
            ParameterInvokes = paramUsuario,
            ParameterInvokesId = paramUsuario.Id,
            CreatedAt = DateTime.UtcNow
        };
        methodValidarCredencialesOverride.ChildAssociations.Add(assocToUsuarioValidar);

        var authenticateMethodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Autenticar",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = [paramUsuario]
        };
        var methodAutenticar = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = authenticateMethodSignature.Id,
            MethodSignature = authenticateMethodSignature,
            ClassAssociated = classAutenticador,
            InheritanceType = MethodInheritanceType.Regular
        };
        classAutenticador.MethodImplementations.Add(methodAutenticar);

        var assocToValidarCredenciales = new MethodAssociationEntity
        {
            Id = Guid.NewGuid(),
            ParentMethodImplementation = methodAutenticar,
            ChildMethodImplementation = methodValidarCredencialesAbstract,
            ParentMethodImplementationId = methodAutenticar.Id,
            ChildMethodImplementationId = methodValidarCredencialesAbstract.Id,
            InvocationType = "this",
            CreatedAt = DateTime.UtcNow
        };
        methodAutenticar.ChildAssociations.Add(assocToValidarCredenciales);

        _methodLogicMock
            .Setup(m => m.GetMethodById(methodAutenticar.Id.ToString()))
            .Returns(methodAutenticar);
        _methodLogicMock
            .Setup(m => m.GetMethodById(methodValidarCredencialesAbstract.Id.ToString()))
            .Returns(methodValidarCredencialesAbstract);
        _methodLogicMock
            .Setup(m => m.GetMethodById(methodValidarCredencialesOverride.Id.ToString()))
            .Returns(methodValidarCredencialesOverride);
        _methodLogicMock
            .Setup(m => m.GetMethodById(methodValidar.Id.ToString()))
            .Returns(methodValidar);

        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(classAutenticador.Id.ToString()))
            .Returns(classAutenticador);
        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(classAutenticadorPassword.Id.ToString()))
            .Returns(classAutenticadorPassword);
        _classLogicMock
            .Setup(c => c.GetAll())
            .Returns([classUsuario, classAutenticador, classAutenticadorPassword]);

        _validatorMock
            .Setup(v => v.ExecuteValidations(methodAutenticar, classAutenticador, classAutenticadorPassword));
        _validatorMock
            .Setup(v => v.ExecuteValidations(methodValidarCredencialesOverride, classAutenticadorPassword, classAutenticadorPassword));
        _validatorMock
            .Setup(v => v.ExecuteValidations(methodValidar, classUsuario, classUsuario));
        _validatorMock
            .Setup(v => v.ValidateParameterInstances(It.IsAny<MethodImplementationEntity>(), It.IsAny<List<ExecuteParameterInstance>>()));

        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());

        var args = new ExecuteMethodEntityArgs(
            referenceTypeId: classAutenticador.Id.ToString(),
            objectTypeId: classAutenticadorPassword.Id.ToString(),
            methodId: methodAutenticar.Id.ToString(),
            pluginName: "PlainText");

        TransformResult result = _service.Execute(args);

        var expected = new[]
        {
            "Autenticador.Autenticar(Usuario usuario) -> Autenticador.Autenticar(Usuario usuario)",
            "    this.ValidarCredenciales(Usuario usuario) -> AutenticadorPassword.ValidarCredenciales(Usuario usuario)",
            "        usuario.Validar() -> Usuario.Validar()"
        };

        var lines = result
            .TransformationResult
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

        lines
            .Should().BeEquivalentTo(expected, o => o.WithStrictOrdering());

        result.ContentType
            .Should().Be("text/plain");
    }
    #endregion

    #region GetAvailablePlugins
    [TestMethod]
    public void GetAvailablePluginsShouldReturnExactlyWhatLoaderReturns()
    {
        var p1 = new PlainTextTransformer();
        var p2 = new PlainTextTransformer();
        _pluginLoaderMock
            .Setup(l => l.GetImplementations())
            .Returns([p1, p2]);

        var result = _service.GetAvailablePlugins();

        result.Should().Equal(p1, p2);
        _pluginLoaderMock.Verify(l => l.GetImplementations(), Times.Once);
    }
    #endregion

    private ExecuteMethodEntityArgs Arrange_ParameterInvocation_Test(out string expectedLine)
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = [],
            MethodImplementations = []
        };

        var parameter = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "edad",
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            InstantiatedType = PredefinedPrimitiveTypeEntities.Int
        };

        var signature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnTypeId = Guid.NewGuid(),
            Parameters = [parameter]
        };

        var impl = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = signature.Id,
            MethodSignature = signature,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            ParentAssociations = [],
            ChildAssociations = []
        };
        classEntity.MethodImplementations.Add(impl);

        _methodLogicMock
            .Setup(m => m.GetMethodById(impl.Id.ToString()))
            .Returns(impl);
        _classLogicMock
            .Setup(c => c.GetClassByIdWithMethods(classEntity.Id.ToString()))
            .Returns(classEntity);
        _classLogicMock
            .Setup(c => c.GetAll())
            .Returns([classEntity]);
        _pluginLoaderMock
            .Setup(pl => pl.GetImplementation("Name", "PlainText"))
            .Returns(new PlainTextTransformer());
        _validatorMock
            .Setup(v => v.ExecuteValidations(
                It.IsAny<MethodImplementationEntity>(),
                It.IsAny<ClassEntity>(),
                It.IsAny<ClassEntity>()));
        _validatorMock
            .Setup(v => v.ValidateParameterInstances(It.IsAny<MethodImplementationEntity>(), It.IsAny<List<ExecuteParameterInstance>>()));

        expectedLine = "TestClass.TestMethod(int edad) -> TestClass.TestMethod(int edad)";

        return new ExecuteMethodEntityArgs(
            referenceTypeId: classEntity.Id.ToString(),
            objectTypeId: classEntity.Id.ToString(),
            methodId: impl.Id.ToString(),
            pluginName: null);
    }
}
