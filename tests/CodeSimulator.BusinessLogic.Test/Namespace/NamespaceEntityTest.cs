using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Namespace.Validator;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Namespace;

[TestClass]
public sealed class NamespaceEntityTest
{
    private Mock<INamespaceEntityRepository> _namespaceEntityRepositoryMock = null;
    private Mock<INamespaceEntityValidator> _namespaceEntityValidatorMock = null;
    private NamespaceEntityLogic _service = null;

    [TestInitialize]
    public void Initialize()
    {
        _namespaceEntityRepositoryMock = new Mock<INamespaceEntityRepository>(MockBehavior.Strict);
        _namespaceEntityValidatorMock = new Mock<INamespaceEntityValidator>(MockBehavior.Strict);
        _service = new NamespaceEntityLogic(_namespaceEntityRepositoryMock.Object,
            _namespaceEntityValidatorMock.Object);
    }

    #region Success
    [TestMethod]
    public void CreateNamespaceSuccess()
    {
        var baseNamespace = new NamespaceEntity()
        {
            Id = Guid.NewGuid(),
            Name = "BaseNamespaceName"
        };

        var args = new CreateNamespaceEntityArgs(
            "MyNamespace",
            baseNamespace.Name);

        _namespaceEntityValidatorMock
            .Setup(x => x.CreateValidations(args))
            .Verifiable();

        _namespaceEntityRepositoryMock
            .Setup(x => x.GetNamespaceByName(baseNamespace.Name))
            .Returns(baseNamespace);

        _namespaceEntityRepositoryMock
            .Setup(x => x.Create(It.Is<NamespaceEntity>(n =>
                n.Name == args.Name && n.BaseNamespaceId == baseNamespace.Id &&
                n.BaseNamespace == baseNamespace)))
            .Verifiable();

        _namespaceEntityRepositoryMock
            .Setup(x => x.SaveChanges())
            .Verifiable();

        var result = _service.Create(args);

        result.Should().NotBeEmpty();
        result.Should().NotBe(Guid.Empty);
        _namespaceEntityRepositoryMock.Verify();
    }

    [TestMethod]
    public void GetAllNamespacesSuccess()
    {
        var namespaces = new List<NamespaceEntity>
        {
            new NamespaceEntity { Id = Guid.NewGuid(), Name = "Namespace1" },
            new NamespaceEntity { Id = Guid.NewGuid(), Name = "Namespace2" }
        };

        _namespaceEntityRepositoryMock
            .Setup(x => x.GetAllWithBaseNamespace())
            .Returns(namespaces);

        var result = _service.GetAll();

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(namespaces);
    }
    #endregion

    #region Failure
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateNamespaceWithEmptyOrNullNameFailure(string name)
    {
        var args = new CreateNamespaceEntityArgs(
            name,
            "BaseNamespaceName");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateNamespaceWithNameLongerThan50CharactersFailure()
    {
        var args = new CreateNamespaceEntityArgs(
            "ThisIsANameThatIsLongerThanFiftyCharactersAndShouldFail",
            "BaseNamespaceName");

        _service.Create(args);
    }
    #endregion

    #region GetNamespaceById
    [TestMethod]
    public void GetNamespacesByIdSuccess()
    {
        var namespaceId = Guid.NewGuid();
        var expectedNamespace = new NamespaceEntity
        {
            Id = namespaceId,
            Name = "TestNamespace"
        };

        _namespaceEntityRepositoryMock
            .Setup(x => x.GetNamespaceById(namespaceId))
            .Returns(expectedNamespace)
            .Verifiable();

        var result = _service.GetNamespaceById(namespaceId);

        result.Should().NotBeNull();
        result.Id.Should().Be(namespaceId);
        result.Name.Should().Be(expectedNamespace.Name);
        _namespaceEntityRepositoryMock.Verify();
    }
    #endregion
}
