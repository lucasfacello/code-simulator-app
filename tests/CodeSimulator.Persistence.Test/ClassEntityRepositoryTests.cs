using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using FluentAssertions;

namespace CodeSimulator.Persistence.Test;

[TestClass]
public sealed class ClassEntityRepositoryTests
{
    private readonly CodeSimulatorDbContext _context;
    private readonly ClassEntityRepository _repository;

    public ClassEntityRepositoryTests()
    {
        _context = CodeSimulatorDbContextTests.CreateContextSqlite();
        _repository = new ClassEntityRepository(_context);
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

    #region GetClassByName
    [TestMethod]
    public void GetDataTypeByNameShouldReturnClassWhenExists()
    {
        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "SearchClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByName("SearchClass");

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
    }

    [TestMethod]
    public void GetDataTypeByNameShouldReturnNullWhenNotExists()
    {
        var result = _repository.GetClassByName("UnknownClass");

        result.Should().BeNull();
    }
    #endregion

    #region GetClassByIdWithAttributes
    [TestMethod]
    public void GetClassByIdWithAttributesShouldReturnClassWithAttributes()
    {
        var idClass = Guid.NewGuid();
        var attributeEntity = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "Attribute1",
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ClassAssociatedId = idClass,
            Access = Accessibility.Public
        };

        var classEntity = new ClassEntity
        {
            Id = idClass,
            Name = "ClassWithAttributes",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            Attributes = [attributeEntity]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByIdWithAttributes(idClass);

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
        result.Attributes.Should().NotBeNullOrEmpty();
        result.Attributes.Should().Contain(a => a.Id == attributeEntity.Id);
    }
    #endregion

    #region GetClassByNameWithMethods
    [TestMethod]
    public void GetClassByNameWithMethodsShouldReturnClassWithMethods()
    {
        var idClass = Guid.NewGuid();

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Method1",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var methodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = idClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var classEntity = new ClassEntity
        {
            Id = idClass,
            Name = "ClassWithMethods",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            MethodImplementations = [methodEntity]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByNameWithMethods("ClassWithMethods");

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
        result.MethodImplementations.Should().NotBeNullOrEmpty();
        result.MethodImplementations.Should().Contain(m => m.Id == methodEntity.Id);
    }
    #endregion

    #region GetClassByIdWithMethods
    [TestMethod]
    public void GetClassByIdWithMethodsShouldReturnClassWithMethods()
    {
        var idClass = Guid.NewGuid();

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Method1",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var methodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = idClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var classEntity = new ClassEntity
        {
            Id = idClass,
            Name = "ClassWithMethods",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            MethodImplementations = [methodEntity]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByIdWithMethods(idClass);

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
        result.MethodImplementations.Should().NotBeNullOrEmpty();
        result.MethodImplementations.Should().Contain(m => m.Id == methodEntity.Id);
    }
    #endregion

    #region GetClassByNameWithAttributesAndMethods
    [TestMethod]
    public void GetClassByNameWithAttributesAndMethodsShouldReturnClassWithAttributesAndMethods()
    {
        var idClass = Guid.NewGuid();
        var attributeEntity = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "Attribute1",
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ClassAssociatedId = idClass,
            Access = Accessibility.Public
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Method1",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var methodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = idClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var classEntity = new ClassEntity
        {
            Id = idClass,
            Name = "ClassWithAttributesAndMethods",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            Attributes = [attributeEntity],
            MethodImplementations = [methodEntity]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByNameWithAttributesAndMethods("ClassWithAttributesAndMethods");

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
        result.Attributes.Should().NotBeNullOrEmpty();
        result.Attributes.Should().Contain(a => a.Id == attributeEntity.Id);
        result.MethodImplementations.Should().NotBeNullOrEmpty();
        result.MethodImplementations.Should().Contain(m => m.Id == methodEntity.Id);
    }
    #endregion

    #region GetAllClassesWithAllMethodsAndParameters
    [TestMethod]
    public void GetAllClassesWithAllMethodsAndParametersShouldReturnAllClassesWithMethodsAndParameters()
    {
        var parameter = new ParameterEntity()
        {
            Id = Guid.NewGuid(),
            Name = "Parameter1",
            DataTypeId = PredefinedClassEntities.String.Id
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Method1",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            Parameters = [parameter]
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = Guid.NewGuid(),
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public
        };

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithMethodsAndParameters",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            MethodImplementations = [method]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetAllClassesWithAllMethodsAndParameters().ToList();

        result.Should().NotBeNullOrEmpty();
        result.Should().Contain(c => c.Id == classEntity.Id);
        result.Should().Contain(c => c.MethodImplementations.Any(m => m.MethodSignature.Name == "Method1"));
        result.Should().Contain(c => c.MethodImplementations.Any(m => m.MethodSignature.Parameters.Any(p => p.Name == "Parameter1")));
    }
    #endregion

    #region GetClassByIdWithBaseClassAndBaseNamespace
    [TestMethod]
    public void GetClassByIdWithBaseClassAndBaseNamespaceShouldReturnClassWithBaseClassAndNamespace()
    {
        var idClass = Guid.NewGuid();
        var baseClass = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "BaseClass",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id
        };

        var classEntity = new ClassEntity
        {
            Id = idClass,
            Name = "ClassWithBase",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = baseClass.Id,
            BaseNamespaceId = PredefinedNamespaceEntities.System.Id,
            BaseClass = baseClass
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByIdWithBaseClassAndBaseNamespace(idClass);

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
        result.BaseClass.Should().NotBeNull();
        result.BaseNamespaceId.Should().Be(PredefinedNamespaceEntities.System.Id);
    }

    #endregion

    #region GetAllClassesWithBaseClassAndBaseNamespace

    [TestMethod]
    public void GetAllClassesWithBaseClassAndBaseNamespaceShouldReturnAllClasses()
    {
        var classEntity1 = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Class1",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            BaseNamespaceId = PredefinedNamespaceEntities.System.Id
        };

        var classEntity2 = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "Class2",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            BaseNamespaceId = PredefinedNamespaceEntities.System.Id
        };

        _repository.Create(classEntity1);
        _repository.Create(classEntity2);
        _repository.SaveChanges();

        var result = _repository.GetAllClassesWithBaseClassAndBaseNamespace().ToList();

        result.Should().NotBeNullOrEmpty();
        result.Should().Contain(c => c.Id == classEntity1.Id);
        result.Should().Contain(c => c.Id == classEntity2.Id);
        result.Should().Contain(c => c.BaseClassId == PredefinedClassEntities.Object.Id);
        result.Should().Contain(c => c.BaseNamespaceId == PredefinedNamespaceEntities.System.Id);
    }
    #endregion

    #region GetAllClassesWithAllAttributes
    [TestMethod]
    public void GetAllClassesWithAllAttributesShouldReturnAllClassesWithAttributes()
    {
        var attribute = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "Attribute1",
            DataTypeId = PredefinedClassEntities.String.Id
        };

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithAttributes",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            Attributes = [attribute]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetAllClassesWithAllAttributes().ToList();

        result.Should().NotBeNullOrEmpty();
        result.Should().Contain(c => c.Id == classEntity.Id);
        result.Should().Contain(c => c.Attributes.Any(a => a.Name == "Attribute1"));
    }
    #endregion

    #region GetClassByIdWithMethodImplementations
    [TestMethod]
    public void GetClassByIdWithMethodImplementationsShouldReturnClassWithMethods()
    {
        var idClass = Guid.NewGuid();

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = "Method1",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
        };

        var methodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = idClass,
            InheritanceType = MethodInheritanceType.Regular,
            Access = Accessibility.Public,
            ParentAssociations = [],
            ChildAssociations = []
        };

        var classEntity = new ClassEntity
        {
            Id = idClass,
            Name = "ClassWithMethods",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            MethodImplementations = [methodEntity]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByIdWithMethodImplementations(idClass);

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
        result.MethodImplementations.Should().NotBeNullOrEmpty();
        result.MethodImplementations.Should().Contain(m => m.Id == methodEntity.Id);
    }
    #endregion

    #region GetClassByIdWithInheritedInterfaces
    [TestMethod]
    public void GetClassByIdWithInheritedInterfacesShouldReturnClassWithInheritedInterfaces()
    {
        var idClass = Guid.NewGuid();
        var inheritedInterface = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InheritedInterface"
        };

        var classEntity = new ClassEntity
        {
            Id = idClass,
            Name = "ClassWithInheritedInterfaces",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            InheritedInterfaces = [inheritedInterface]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByIdWithInheritedInterfaces(idClass);

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
        result.InheritedInterfaces.Should().NotBeNullOrEmpty();
        result.InheritedInterfaces.Should().Contain(i => i.Id == inheritedInterface.Id);
    }
    #endregion

    #region GetClassByIdWithInheritedInterfacesAndSignatures
    [TestMethod]
    public void GetClassByIdWithInheritedInterfacesAndSignaturesShouldReturnClassWithInheritedInterfacesAndSignatures()
    {
        var idClass = Guid.NewGuid();
        var inheritedInterface = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = "InheritedInterface",
            MethodSignatures = [
                new MethodSignatureEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "InheritedMethod",
                    ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id
                }

            ]
        };

        var classEntity = new ClassEntity
        {
            Id = idClass,
            Name = "ClassWithInheritedInterfacesAndSignatures",
            Inheritance = ClassInheritanceType.Concrete,
            BaseClassId = PredefinedClassEntities.Object.Id,
            InheritedInterfaces = [inheritedInterface]
        };

        _repository.Create(classEntity);
        _repository.SaveChanges();

        var result = _repository.GetClassByIdWithInheritedInterfacesAndSignatures(idClass);

        result.Should().NotBeNull();
        result.Id.Should().Be(classEntity.Id);
        result.Name.Should().Be(classEntity.Name);
        result.InheritedInterfaces.Should().NotBeNullOrEmpty();
        result.InheritedInterfaces.Should().Contain(i => i.Id == inheritedInterface.Id);
        result.InheritedInterfaces.First().MethodSignatures.Should().NotBeNullOrEmpty();
    }
    #endregion
}
