using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using FluentAssertions;

namespace CodeSimulator.Persistence.Test;

[TestClass]
public sealed class DataTypeEntityRepositoryTest
{
    private readonly CodeSimulatorDbContext _context;
    private readonly DataTypeEntityRepository _repository;

    public DataTypeEntityRepositoryTest()
    {
        _context = CodeSimulatorDbContextTests.CreateContextSqlite();
        _repository = new DataTypeEntityRepository(_context);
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

    #region GetPrimitiveTypeByName
    [TestMethod]
    public void GetPrimitiveTypeByNameValidNameReturnsCorrectPrimitiveType()
    {
        var expectedPrimitiveType = PredefinedPrimitiveTypeEntities.Int;

        var result = _repository.GetDataTypeByName("int");

        result.Should().NotBeNull();
        result.Name.Should().Be(expectedPrimitiveType.Name);
        result.Id.Should().Be(expectedPrimitiveType.Id);
    }

    [TestMethod]
    public void GetDataTypeByNameValidClassNameReturnsCorrectClassEntity()
    {
        var expectedClass = PredefinedClassEntities.Object;

        var result = _repository.GetDataTypeByName("Object");

        result.Should().NotBeNull();
        result.Id.Should().Be(expectedClass.Id);
        result.Name.Should().Be(expectedClass.Name);
    }
    #endregion

    #region Exists
    [TestMethod]
    public void ExistsWithValidPredicateReturnsTrueForExistingPrimitiveType()
    {
        var exists = _repository.Exists(x => x.Name == "int");

        exists.Should().BeTrue();
    }
    #endregion
}
