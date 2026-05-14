using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using FluentAssertions;

namespace CodeSimulator.Persistence.Test;

[TestClass]
public sealed class AttributeEntityRepositoryTest
{
    private readonly CodeSimulatorDbContext _context;
    private readonly IAttributeEntityRepository _repository;
    private readonly ClassEntityRepository _classEntityRepository;

    public AttributeEntityRepositoryTest()
    {
        _context = CodeSimulatorDbContextTests.CreateContextSqlite();
        _repository = new AttributeEntityRepository(_context);
        _classEntityRepository = new ClassEntityRepository(_context);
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

    #region GetAttributeByIdWithDataType

    [TestMethod]
    public void GetAttributeByIdShouldReturnAttributeWhenExists()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassForGetAttribute",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        _classEntityRepository.Create(classEntity);
        _classEntityRepository.SaveChanges();

        var charDataType = _context.PrimitiveTypeEntities.First(x => x.Name == "char");

        var attributeEntity = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "AttributeToFind",
            Access = Accessibility.Public,
            DataType = charDataType,
            DataTypeId = charDataType.Id,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            Scope = MemberScope.Instance,
        };

        _repository.Create(attributeEntity);
        _repository.SaveChanges();

        var result = _repository.GetAttributeByIdWithDataType(attributeEntity.Id);

        result.Should().NotBeNull();
        result.Id.Should().Be(attributeEntity.Id);
        result.Name.Should().Be(attributeEntity.Name);
    }

    #endregion
}
