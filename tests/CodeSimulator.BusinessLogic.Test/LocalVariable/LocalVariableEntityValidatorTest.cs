using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.LocalVariable.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.LocalVariable;

[TestClass]
public class LocalVariableEntityValidatorTest
{
    private Mock<IClassEntityRepository> _classEntityRepositoryMock = null!;
    private LocalVariableEntityValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _classEntityRepositoryMock = new Mock<IClassEntityRepository>();
        _validator = new LocalVariableEntityValidator(_classEntityRepositoryMock.Object);
    }

    #region Success
    [TestMethod]
    public void CreateLocalVariableValidationsShouldPassWhenNameIsUniqueAndMethodIsNotAbstract()
    {
        var method = new MethodImplementationEntity
        {
            InheritanceType = MethodInheritanceType.Regular,
            LocalVariables = [new LocalVariableEntity { Name = "a" }]
        };

        var args = new CreateLocalVariableEntityArgs("b", PredefinedPrimitiveTypeEntities.Int.Name);

        _validator.CreateLocalVariableValidations(args, method);
    }

    [TestMethod]
    public void CreateLocalVariableValidationsWithValidInstantiatedTypeShouldPass()
    {
        var args = new CreateLocalVariableEntityArgs(
            "variableName",
            "Animal",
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

        var method = new MethodImplementationEntity
        {
            InheritanceType = MethodInheritanceType.Regular,
            LocalVariables = []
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

        _validator.CreateLocalVariableValidations(args, method);
    }

    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateLocalVariableValidationsShouldThrowWhenLocalVariableWithSameNameAlreadyExists()
    {
        var methodSignature = new MethodSignatureEntity
        {
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
        };

        var method = new MethodImplementationEntity
        {
            MethodSignature = methodSignature,
            LocalVariables = [new LocalVariableEntity() { Name = "x" }]
        };

        var args = new CreateLocalVariableEntityArgs("x", PredefinedPrimitiveTypeEntities.Int.Name);

        _validator.CreateLocalVariableValidations(args, method);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateLocalVariableValidationsShouldThrowWhenMethodIsAbstract()
    {
        var methodSignature = new MethodSignatureEntity
        {
            Name = "TestMethod",
            ReturnType = PredefinedPrimitiveTypeEntities.Void,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
        };

        var method = new MethodImplementationEntity
        {
            MethodSignature = methodSignature,
            InheritanceType = MethodInheritanceType.Abstract,
            LocalVariables = []
        };

        var args = new CreateLocalVariableEntityArgs("temp", PredefinedPrimitiveTypeEntities.Int.Name);

        _validator.CreateLocalVariableValidations(args, method);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateLocalVariableValidationsWithInvalidInstantiatedTypeShouldThrow()
    {
        var args = new CreateLocalVariableEntityArgs(
            "variableName",
            "Animal",
            "Vehiculo");

        var method = new MethodImplementationEntity
        {
            InheritanceType = MethodInheritanceType.Regular,
            LocalVariables = []
        };

        var referenceType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Animal"
        };
        var invalidInstanceType = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Vehiculo",
            BaseClass = null
        };

        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Animal"))
            .Returns(referenceType);
        _classEntityRepositoryMock
            .Setup(x => x.GetClassByName("Vehiculo"))
            .Returns(invalidInstanceType);

        _validator.CreateLocalVariableValidations(args, method);
    }

    #endregion
}
