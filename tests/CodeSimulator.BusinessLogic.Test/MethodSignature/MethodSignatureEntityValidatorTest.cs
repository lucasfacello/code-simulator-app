using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Validator;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.MethodSignature;

[TestClass]
public sealed class MethodSignatureEntityValidatorTest
{
    private Mock<IMethodSignatureEntityRepository> _methodSignatureEntityRepositoryMock = null!;
    private Mock<IInterfaceEntityRepository> _interfaceEntityRepositoryMock = null!;
    private MethodSignatureEntityValidator _validator = null!;

    [TestInitialize]
    public void Initialize()
    {
        _methodSignatureEntityRepositoryMock = new Mock<IMethodSignatureEntityRepository>();
        _interfaceEntityRepositoryMock = new Mock<IInterfaceEntityRepository>();
        _validator = new MethodSignatureEntityValidator(
            _methodSignatureEntityRepositoryMock.Object,
            _interfaceEntityRepositoryMock.Object);
    }

    #region CreateValidations
    #region Success
    [TestMethod]
    public void CreateValidationsShouldPassWhenInterfaceExistsAndMethodDoesNotExist()
    {
        var interfaceId = Guid.NewGuid();
        var args = new CreateMethodSignatureEntityArgs("MyMethod", "Void");
        var interfaceEntity = new InterfaceEntity { Id = interfaceId, Name = "IMyInterface" };

        _interfaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<InterfaceEntity, bool>>(predicate =>
                predicate(interfaceEntity))))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(r => r.GetInterfaceByName(interfaceId.ToString()))
            .Returns(interfaceEntity);

        _methodSignatureEntityRepositoryMock
            .Setup(r => r.GetAllWithParameters())
            .Returns([]);

        _validator.CreateValidations(args, interfaceId.ToString());
    }

    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void CreateValidationsShouldThrowWhenInterfaceDoesNotExist()
    {
        var interfaceId = Guid.NewGuid();
        var args = new CreateMethodSignatureEntityArgs("MyMethod", "Void");

        _interfaceEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(false);

        _validator.CreateValidations(args, interfaceId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(EntityAlreadyExistsException))]
    public void CreateValidationsShouldThrowWhenMethodWithSameNameAndNoParamsAlreadyExistsInInterface()
    {
        var interfaceId = Guid.NewGuid();
        var args = new CreateMethodSignatureEntityArgs("DuplicateMethod", "Void");

        var interfaceEntity = new InterfaceEntity { Id = interfaceId, Name = "IMyInterface" };

        var existingMethod = new MethodSignatureEntity
        {
            Name = "DuplicateMethod",
            InterfaceAssociatedId = interfaceId,
            Parameters = []
        };

        _interfaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<InterfaceEntity, bool>>(predicate =>
                predicate(interfaceEntity))))
            .Returns(true);

        _interfaceEntityRepositoryMock
            .Setup(r => r.GetById(interfaceId))
            .Returns(interfaceEntity);

        _methodSignatureEntityRepositoryMock
            .Setup(r => r.GetAllWithParameters())
            .Returns([existingMethod]);

        _validator.CreateValidations(args, interfaceId.ToString());
    }
    #endregion
    #endregion

    #region DeleteValidations
    #region Success
    [TestMethod]
    public void DeleteValidationsShouldPassWhenMethodSignatureIsValid()
    {
        var methodSignatureId = Guid.NewGuid();
        var methodSignature = new MethodSignatureEntity
        {
            Id = methodSignatureId,
            Name = "TestMethod",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            ReturnType = PredefinedPrimitiveTypeEntities.Void
        };

        _methodSignatureEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodSignatureEntity, bool>>(predicate =>
                predicate(methodSignature))))
            .Returns(true);

        _methodSignatureEntityRepositoryMock
            .Setup(r => r.GetById(methodSignatureId))
            .Returns(methodSignature);

        _validator.DeleteValidations(methodSignatureId.ToString());
    }

    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void DeleteValidationsShouldThrowWhenMethodSignatureDoesNotExist()
    {
        var methodSignatureId = Guid.NewGuid();
        var fake = new MethodSignatureEntity { Id = methodSignatureId, Name = "FakeMethod" };

        _methodSignatureEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodSignatureEntity, bool>>(predicate =>
                !predicate(fake))))
            .Returns(false);

        _validator.DeleteValidations(methodSignatureId.ToString());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenMethodSignatureIsPredefined()
    {
        var predefinedSignature = PredefinedMethodEntities.ObjectMethodsForSeed.First().MethodSignature;
        var predefinedId = predefinedSignature.Id;

        _methodSignatureEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<MethodSignatureEntity, bool>>(predicate =>
                predicate(predefinedSignature))))
            .Returns(true);

        _methodSignatureEntityRepositoryMock
            .Setup(r => r.GetById(predefinedId))
            .Returns(predefinedSignature);

        _validator.DeleteValidations(predefinedId.ToString());
    }
    #endregion
    #endregion
}
