using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using FluentAssertions;

namespace CodeSimulator.Persistence.Test;

[TestClass]
public sealed class MethodSignatureEntityRepositoryTest
{
    private readonly CodeSimulatorDbContext _context;
    private readonly MethodSignatureEntityRepository _repository;

    public MethodSignatureEntityRepositoryTest()
    {
        _context = CodeSimulatorDbContextTests.CreateContextSqlite();
        _repository = new MethodSignatureEntityRepository(_context);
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

    #region GetByIdWithParameters
    [TestMethod]
    public void GetByIdWithParametersShouldReturnMethodSignatureWithParameters()
    {
        var methodSignature = new MethodSignatureEntity
        {
            Name = "TestMethod",
            Parameters = [new ParameterEntity { Name = "param1" }, new ParameterEntity { Name = "param2" }]
        };

        _context.MethodSignatureEntities.Add(methodSignature);
        _context.SaveChanges();

        var result = _repository.GetByIdWithParameters(methodSignature.Id);

        result.Should().NotBeNull();
        result.Name.Should().Be("TestMethod");
        result.Parameters.Should().HaveCount(2);
        result.Parameters[0].Name.Should().Be("param1");
        result.Parameters[1].Name.Should().Be("param2");
    }
    #endregion

    #region GetAllWithParameters
    [TestMethod]
    public void GetAllWithParametersShouldReturnAllMethodSignaturesWithParameters()
    {
        var methodSignature1 = new MethodSignatureEntity
        {
            Name = "CustomMethod1",
            Parameters = [new ParameterEntity { Name = "param1" }]
        };
        var methodSignature2 = new MethodSignatureEntity
        {
            Name = "CustomMethod2",
            Parameters = [new ParameterEntity { Name = "param2" }, new ParameterEntity { Name = "param3" }]
        };

        _context.MethodSignatureEntities.AddRange(methodSignature1, methodSignature2);
        _context.SaveChanges();

        var result = _repository.GetAllWithParameters()
            .Where(ms => ms.Name.StartsWith("CustomMethod"))
            .ToList();

        result.Should().HaveCount(2);
    }
    #endregion
}
