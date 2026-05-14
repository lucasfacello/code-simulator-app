using CodeSimulator.BusinessLogic.Namespace.Entities;
using FluentAssertions;

namespace CodeSimulator.Persistence.Test;

[TestClass]
public sealed class NamespaceEntityRepositoryTest
{
    private readonly CodeSimulatorDbContext _context;
    private readonly NamespaceEntityRepository _repository;

    public NamespaceEntityRepositoryTest()
    {
        _context = CodeSimulatorDbContextTests.CreateContextSqlite();
        _repository = new NamespaceEntityRepository(_context);
    }

    [TestInitialize]
    public void Setup()
    {
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    #region GetNamespaceByName
    [TestMethod]
    public void GetNamespaceByNameValidNameReturnsCorrectNamespace()
    {
        var namespaceEntity = new NamespaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace"
        };

        _context.NamespaceEntities.Add(namespaceEntity);
        _context.SaveChanges();

        var result = _repository.GetNamespaceByName("TestNamespace");

        result.Should().NotBeNull();
        result.Name.Should().Be("TestNamespace");
        result.Id.Should().Be(namespaceEntity.Id);
        result.Should().Be(namespaceEntity);
    }
    #endregion

    #region GetNamespaceById
    [TestMethod]
    public void GetNamespaceByIdValidIdReturnsCorrectNamespace()
    {
        var namespaceEntity = new NamespaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace"
        };

        _context.NamespaceEntities.Add(namespaceEntity);
        _context.SaveChanges();

        var result = _repository.GetNamespaceById(namespaceEntity.Id);

        result.Should().NotBeNull();
        result.Name.Should().Be("TestNamespace");
        result.Id.Should().Be(namespaceEntity.Id);
    }
    #endregion

    #region GetAllWithBaseNamespace
    [TestMethod]
    public void GetAllWithBaseNamespaceReturnsAllNamespacesWithBase()
    {
        var baseNamespace = new NamespaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseNamespace"
        };

        var childNamespace = new NamespaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "ChildNamespace",
            BaseNamespace = baseNamespace
        };

        _context.NamespaceEntities.Add(baseNamespace);
        _context.NamespaceEntities.Add(childNamespace);
        _context.SaveChanges();

        var result = _repository.GetAllWithBaseNamespace();

        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().Contain(n => n.Name == "BaseNamespace");
        result.Should().Contain(n => n.Name == "ChildNamespace");
    }
    #endregion
}
