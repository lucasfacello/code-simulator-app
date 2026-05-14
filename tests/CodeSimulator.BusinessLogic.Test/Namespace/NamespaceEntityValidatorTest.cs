using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Namespace.Validator;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Namespace;

[TestClass]
public class NamespaceEntityValidatorTest
{
    private NamespaceEntityValidator _validator = null!;
    private Mock<INamespaceEntityRepository> _namespaceEntityRepositoryMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _namespaceEntityRepositoryMock = new Mock<INamespaceEntityRepository>(MockBehavior.Strict);
        _validator = new NamespaceEntityValidator(_namespaceEntityRepositoryMock.Object);
    }

    #region CreateValidations
    #region Success
    [TestMethod]
    public void CreateValidationsShouldSucceedWhenAllValidationsPass()
    {
        var args = new CreateNamespaceEntityArgs(
            "MyNamespace",
            "BaseNamespace");

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(new NamespaceEntity { Name = "MyNamespace" }))))
            .Returns(false);

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(new NamespaceEntity { Name = "BaseNamespace" }))))
            .Returns(true);

        _validator.CreateValidations(args);
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityAlreadyExistsException))]
    public void CreateValidationsShouldThrowWhenNamespaceAlreadyExists()
    {
        var args = new CreateNamespaceEntityArgs(
            "ExistingNamespace",
            "BaseNamespace");

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(new NamespaceEntity { Name = "ExistingNamespace" }))))
            .Returns(true);

        _validator.CreateValidations(args);
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void CreateValidationsShouldThrowWhenBaseNamespaceDoesNotExist()
    {
        var args = new CreateNamespaceEntityArgs(
            "MyNamespace",
            "NonExistentBaseNamespace");

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(new NamespaceEntity { Name = "MyNamespace" }))))
            .Returns(false);

        _namespaceEntityRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(new NamespaceEntity { Name = "NonExistentBaseNamespace" }))))
            .Returns(false);

        _validator.CreateValidations(args);
    }
    #endregion
    #endregion
}
