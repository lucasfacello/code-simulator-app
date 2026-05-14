using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using FluentAssertions;

namespace CodeSimulator.Persistence.Test;

[TestClass]

public sealed class MethodImplementationEntityRepositoryTest
{
    private readonly CodeSimulatorDbContext _context;
    private readonly MethodImplementationEntityRepository _repository;
    private readonly ClassEntityRepository _classEntityRepository;
    public MethodImplementationEntityRepositoryTest()
    {
        _context = CodeSimulatorDbContextTests.CreateContextSqlite();
        _repository = new MethodImplementationEntityRepository(_context);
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

    #region GetMethodById

    [TestMethod]
    public void GetMethodByIdShouldReturnMethodEntityFromDatabase()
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

        var methodSignature = new MethodSignatureEntity
        {
            Name = "ValidMethodName",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
        };

        var methodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Abstract,
            Scope = MemberScope.Instance,
            ParentAssociations = [],
            ChildAssociations = []
        };

        _repository.Create(methodEntity);
        _repository.SaveChanges();

        var result = _repository.GetMethodById(methodEntity.Id);

        result.Should().NotBeNull();
        result.Id.Should().Be(methodEntity.Id);
    }
    #endregion

    #region GetAllMethodsWithParameters
    [TestMethod]
    public void GetAllMethodsWithParametersShouldReturnAllMethodsWithParameters()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassForGetMethodWithParameters",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        _classEntityRepository.Create(classEntity);
        _classEntityRepository.SaveChanges();

        var parameter1 = new ParameterEntity
        {
            Id = Guid.NewGuid(),
            Name = "param1",
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var methodSignature1 = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "MethodWithParameters1",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            Parameters = [parameter1]
        };

        var methodEntity1 = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature1.Id,
            MethodSignature = methodSignature1,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Abstract,
            Scope = MemberScope.Instance,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var methodSignature2 = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "MethodWithParameters2",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
        };

        var methodEntity2 = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature2.Id,
            MethodSignature = methodSignature2,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Abstract,
            Scope = MemberScope.Instance
        };

        _repository.Create(methodEntity1);
        _repository.Create(methodEntity2);
        _repository.SaveChanges();

        var result = _repository.GetAllMethodsWithParameters();

        result.Should().NotBeNull();
        result.Should().HaveCount(10);
        result.Should().Contain(m => m.Id == methodEntity1.Id);
        result.Should().Contain(m => m.Id == methodEntity2.Id);
        result.Should().Contain(m => m.MethodSignature.Parameters == methodEntity1.MethodSignature.Parameters);
        result.Should().Contain(m => m.MethodSignature.Parameters == methodEntity2.MethodSignature.Parameters);
    }
    #endregion

    #region GetAllMethodsWithLocalVariables
    [TestMethod]
    public void GetAllMethodsWithLocalVariablesShouldReturnAllMethodsWithLocalVariables()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassForGetMethodWithLocalVariables",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        _classEntityRepository.Create(classEntity);
        _classEntityRepository.SaveChanges();

        var methodSignature1 = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "MethodWithLocalVariables1",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
        };

        var methodEntity1 = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature1.Id,
            MethodSignature = methodSignature1,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Abstract,
            Scope = MemberScope.Instance,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var methodSignature2 = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "MethodWithLocalVariables2",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
        };

        var methodEntity2 = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature2.Id,
            MethodSignature = methodSignature2,
            ClassAssociatedId = classEntity.Id,
            ClassAssociated = classEntity,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Abstract,
            ParentAssociations = [],
            ChildAssociations = []
        };

        _repository.Create(methodEntity1);
        _repository.Create(methodEntity2);
        _repository.SaveChanges();

        var result = _repository.GetAllMethodsWithLocalVariables();

        result.Should().NotBeNull();
        result.Should().HaveCount(10);
        result.Should().Contain(m => m.Id == methodEntity1.Id);
        result.Should().Contain(m => m.Id == methodEntity2.Id);
        result.Should().Contain(m => m.LocalVariables == methodEntity1.LocalVariables);
        result.Should().Contain(m => m.LocalVariables == methodEntity2.LocalVariables);
    }
    #endregion

    #region AssociateMethods
    [TestMethod]
    public void CreateAssociationShouldPersistAssociationInDatabase()
    {
        var parentSignatureMethod = new MethodSignatureEntity
        {
            Name = "ParentMethod",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var parentMethod = new MethodImplementationEntity
        {
            MethodSignatureId = parentSignatureMethod.Id,
            MethodSignature = parentSignatureMethod,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Abstract,
            Scope = MemberScope.Instance,
            ClassAssociated = new ClassEntity { Name = "TestClass", Inheritance = ClassInheritanceType.Concrete },
            ParentAssociations = [],
            ChildAssociations = []
        };

        var childSignatureMethod = new MethodSignatureEntity
        {
            Name = "ChildMethod",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var childMethod = new MethodImplementationEntity
        {
            MethodSignatureId = childSignatureMethod.Id,
            MethodSignature = childSignatureMethod,
            Access = Accessibility.Public,
            InheritanceType = MethodInheritanceType.Regular,
            Scope = MemberScope.Instance,
            ClassAssociated = new ClassEntity { Name = "TestClass", Inheritance = ClassInheritanceType.Concrete },
            ParentAssociations = [],
            ChildAssociations = []
        };

        _context.MethodImplementationEntities.AddRange(parentMethod, childMethod);
        _context.SaveChanges();

        var association = new MethodAssociationEntity
        {
            ParentMethodImplementationId = parentMethod.Id,
            ChildMethodImplementationId = childMethod.Id
        };

        _repository.CreateAssociation(association);
        _context.SaveChanges();

        var savedAssociation = _context.MethodAssociations
            .FirstOrDefault(a =>
                a.ParentMethodImplementationId == parentMethod.Id &&
                a.ChildMethodImplementationId == childMethod.Id);

        savedAssociation.Should().NotBeNull();
    }

    #endregion
}
