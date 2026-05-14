using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using FluentAssertions;

namespace CodeSimulator.Persistence.Test;

[TestClass]
public sealed class InterfaceEntityRepositoryTest
{
    private readonly CodeSimulatorDbContext _context;
    private readonly InterfaceEntityRepository _repository;

    public InterfaceEntityRepositoryTest()
    {
        _context = CodeSimulatorDbContextTests.CreateContextSqlite();
        _repository = new InterfaceEntityRepository(_context);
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

    #region GetInterfaceByName
    [TestMethod]
    public void GetInterfaceByNameShouldReturnInterface()
    {
        var interfaceEntity = new InterfaceEntity
        {
            Name = "TestInterface"
        };

        _context.InterfaceEntities.Add(interfaceEntity);
        _context.SaveChanges();

        var result = _repository.GetInterfaceByName("TestInterface");

        result.Should().NotBeNull();
        result.Name.Should().Be("TestInterface");
    }
    #endregion

    #region GetInterfaceByNameWithMethodSignatures
    [TestMethod]
    public void GetInterfaceByNameWithMethodSignaturesShouldReturnInterfaceWithMethods()
    {
        var interfaceEntity = new InterfaceEntity
        {
            Name = "TestInterface",
            MethodSignatures = [new MethodSignatureEntity { Name = "TestMethod" }]
        };

        _context.InterfaceEntities.Add(interfaceEntity);
        _context.SaveChanges();

        var result = _repository.GetInterfaceByNameWithMethodSignatures("TestInterface");

        result.Should().NotBeNull();
        result.Name.Should().Be("TestInterface");
        result.MethodSignatures.Should().NotBeEmpty();
        result.MethodSignatures.First().Name.Should().Be("TestMethod");
    }
    #endregion

    #region IsInterfaceInheritedByAnyClass
    [TestMethod]
    public void IsInterfaceInheritedByAnyClassShouldReturnTrueWhenInherited()
    {
        var interfaceEntity = new InterfaceEntity
        {
            Name = "ITest"
        };

        var classEntity = new ClassEntity
        {
            Name = "MyClass",
            InheritedInterfaces = [interfaceEntity]
        };

        _context.InterfaceEntities.Add(interfaceEntity);
        _context.ClassEntities.Add(classEntity);
        _context.SaveChanges();

        var result = _repository.IsInterfaceInheritedByAnyClass(interfaceEntity.Id);

        result.Should().BeTrue();
    }
    #endregion

    #region GetInterfaceByIdWithMethodSignatures
    [TestMethod]
    public void GetInterfaceByIdWithMethodSignaturesShouldReturnInterfaceWithMethods()
    {
        var interfaceEntity = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestInterface",
            MethodSignatures = [new MethodSignatureEntity { Name = "TestMethod" }]
        };

        _context.InterfaceEntities.Add(interfaceEntity);
        _context.SaveChanges();

        var result = _repository.GetInterfaceByIdWithMethodSignatures(interfaceEntity.Id);

        result.Should().NotBeNull();
        result.Name.Should().Be("TestInterface");
        result.MethodSignatures.Should().NotBeEmpty();
        result.MethodSignatures.First().Name.Should().Be("TestMethod");
    }
    #endregion

    #region GetAllWithNamespace
    [TestMethod]
    public void GetAllInterfacesShouldReturnAllInterfaces()
    {
        var interface1 = new InterfaceEntity { Name = "Interface1", BaseNamespace = new NamespaceEntity { Name = "TestNamespace2" } };
        var interface2 = new InterfaceEntity { Name = "Interface2", BaseNamespace = new NamespaceEntity { Name = "TestNamespace" } };

        _context.InterfaceEntities.AddRange(interface1, interface2);
        _context.SaveChanges();

        var result = _repository.GetAllWithNamespace();

        result.Should().NotBeEmpty();
        result.Should().Contain(i => i.Name == "Interface1");
        result.Should().Contain(i => i.Name == "Interface2");
        result.Should().Contain(i => i.BaseNamespace.Name == "TestNamespace2");
        result.Should().Contain(i => i.BaseNamespace.Name == "TestNamespace");
    }
    #endregion
}
