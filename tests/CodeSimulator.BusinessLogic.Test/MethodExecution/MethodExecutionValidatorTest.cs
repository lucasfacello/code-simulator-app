using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodExecution.Entities;
using CodeSimulator.BusinessLogic.MethodExecution.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.MethodExecution;

[TestClass]
public sealed class MethodExecutionValidatorTest
{
    private Mock<IClassEntityLogic> _classLogicMock = null;
    private MethodExecutionValidator _validator = null!;

    [TestInitialize]
    public void Initialize()
    {
        _classLogicMock = new Mock<IClassEntityLogic>();
        _validator = new MethodExecutionValidator(_classLogicMock.Object);
    }

    #region Execute
    #region Success
    [TestMethod]
    public void ExecuteValidationsShouldPassWhenAllConditionsAreMet()
    {
        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var derivedClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "DerivedClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = baseClass,
            BaseClassId = baseClass.Id
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = derivedClass.Id,
            ClassAssociated = derivedClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        derivedClass.MethodImplementations.Add(method);

        _validator.ExecuteValidations(method, baseClass, derivedClass);
    }

    [TestMethod]
    public void ValidateParameterInstancesShouldPassWhenAllInstancesAreValid()
    {
        var animal = new ClassEntity { Id = Guid.NewGuid(), Name = "Animal" };
        var perro = new ClassEntity { Id = Guid.NewGuid(), Name = "Perro", BaseClass = animal };

        var parameter = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "p",
            DataTypeId = animal.Id,
            DataType = animal
        };

        var method = new MethodImplementationEntity
        {
            MethodSignature = new MethodSignatureEntity
            {
                Id = Guid.NewGuid(),
                Name = "MiMetodo",
                Parameters = [parameter]
            }
        };

        var instances = new List<ExecuteParameterInstance>
        {
            new ExecuteParameterInstance
            {
                ParameterId = parameter.Id.ToString(),
                InstantiatedTypeName = "Perro"
            }
        };

        _classLogicMock
            .Setup(c => c.GetClassByName("Perro"))
            .Returns(perro);

        _classLogicMock
            .Setup(c => c.GetClassByName("Animal"))
            .Returns(animal);

        _validator.ValidateParameterInstances(method, instances);
    }

    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ExecuteValidationsShouldThrowWhenMethodIsNotInClass()
    {
        var classReference = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "MyClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var classObject = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "MyClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var methodSignature = new MethodSignatureEntity
        {
            Name = "MyMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodSignature,
            ClassAssociated = classObject
        };

        _validator.ExecuteValidations(method, classReference, classObject);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ExecuteValidationsShouldThrowWhenObjectIsAbstract()
    {
        var classObject = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object,
        };

        var methodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            ClassAssociatedId = classObject.Id,
            ClassAssociated = classObject,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        var classReference = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = [],
            MethodImplementations = [methodEntity]
        };

        _validator.ExecuteValidations(methodEntity, classReference, classObject);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ExecuteValidationsShouldThrowWhenObjectIsNotSubclassOfReference()
    {
        var methodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        var classReference = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Base",
            Inheritance = ClassInheritanceType.Concrete,
            Attributes = [],
            MethodImplementations = [methodEntity]
        };

        var classObject = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Unrelated",
            Inheritance = ClassInheritanceType.Concrete,
            Attributes = [],
            BaseClassId = PredefinedClassEntities.Object.Id,
            BaseClass = PredefinedClassEntities.Object
        };

        methodEntity.ClassAssociated = classObject;
        methodEntity.ClassAssociatedId = classObject.Id;

        _validator.ExecuteValidations(methodEntity, classReference, classObject);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ValidateParameterInstancesShouldThrowWhenInstanceIsNotSubclassOfReference()
    {
        var animal = new ClassEntity { Id = Guid.NewGuid(), Name = "Animal" };
        var vehiculo = new ClassEntity { Id = Guid.NewGuid(), Name = "Vehiculo" };

        var parameter = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "p",
            DataTypeId = animal.Id,
            DataType = animal
        };

        var method = new MethodImplementationEntity
        {
            MethodSignature = new MethodSignatureEntity
            {
                Id = Guid.NewGuid(),
                Name = "MiMetodo",
                Parameters = [parameter]
            }
        };

        var instances = new List<ExecuteParameterInstance>
        {
            new ExecuteParameterInstance
            {
                ParameterId = parameter.Id.ToString(),
                InstantiatedTypeName = "Vehiculo"
            }
        };

        _classLogicMock
            .Setup(c => c.GetClassByName("Vehiculo"))
            .Returns(vehiculo);

        _validator.ValidateParameterInstances(method, instances);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ValidateParameterInstancesShouldThrowWhenParameterDoesNotExist()
    {
        var method = new MethodImplementationEntity
        {
            MethodSignature = new MethodSignatureEntity
            {
                Id = Guid.NewGuid(),
                Name = "MiMetodo",
                Parameters = []
            }
        };

        var fakeId = Guid.NewGuid();
        var instances = new List<ExecuteParameterInstance>
        {
            new ExecuteParameterInstance
            {
                ParameterId = fakeId.ToString(),
                InstantiatedTypeName = "Animal"
            }
        };

        _validator.ValidateParameterInstances(method, instances);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ValidateParameterInstancesShouldThrowWhenAssigningInstanceToPrimitiveParameter()
    {
        var parameter = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "x",
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            DataType = PredefinedPrimitiveTypeEntities.Int
        };

        var method = new MethodImplementationEntity
        {
            MethodSignature = new MethodSignatureEntity
            {
                Id = Guid.NewGuid(),
                Name = "MiMetodo",
                Parameters = [parameter]
            }
        };

        var instances = new List<ExecuteParameterInstance>
        {
            new ExecuteParameterInstance
            {
                ParameterId = parameter.Id.ToString(),
                InstantiatedTypeName = "Perro"
            }
        };

        _validator.ValidateParameterInstances(method, instances);
    }
    #endregion
    #endregion
}
