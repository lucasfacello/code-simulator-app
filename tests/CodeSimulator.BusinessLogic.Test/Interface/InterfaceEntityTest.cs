using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.Interface.Validator;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Interface;

[TestClass]
public sealed class InterfaceEntityTest
{
    private Mock<IInterfaceEntityRepository> _interfaceEntityRepositoryMock = null!;
    private Mock<INamespaceEntityLogic> _namespaceEntityLogicMock = null!;
    private Mock<IMethodSignatureEntityLogic> _methodSignatureEntityLogicMock = null!;
    private Mock<IInterfaceEntityValidator> _interfaceEntityValidatorMock = null!;
    private InterfaceEntityLogic _service = null!;

    [TestInitialize]
    public void Initialize()
    {
        _interfaceEntityRepositoryMock = new Mock<IInterfaceEntityRepository>();
        _namespaceEntityLogicMock = new Mock<INamespaceEntityLogic>();
        _methodSignatureEntityLogicMock = new Mock<IMethodSignatureEntityLogic>();
        _interfaceEntityValidatorMock = new Mock<IInterfaceEntityValidator>();
        _service = new InterfaceEntityLogic(_interfaceEntityRepositoryMock.Object,
            _namespaceEntityLogicMock.Object, _methodSignatureEntityLogicMock.Object,
            _interfaceEntityValidatorMock.Object);
    }

    #region Create
    #region Success
    [TestMethod]
    public void CreateShouldReturnNewInterfaceIdWhenValidArgs()
    {
        var baseNamespace = PredefinedNamespaceEntities.System;

        var args = new CreateInterfaceEntityArgs(
            "IName", baseNamespace.Name);

        _interfaceEntityValidatorMock
            .Setup(x => x.CreateValidations(args))
            .Verifiable();

        _namespaceEntityLogicMock.Setup(x => x.GetNamespaceByName(args.BaseNamespaceName))
            .Returns(baseNamespace);

        _interfaceEntityRepositoryMock
            .Setup(x => x.Create(It.Is<InterfaceEntity>(n =>
                n.Name == args.Name && n.BaseNamespaceId == baseNamespace.Id &&
                n.BaseNamespace == baseNamespace)))
            .Verifiable();

        var result = _service.Create(args);

        result.Should().NotBeEmpty();
        result.Should().NotBe(Guid.Empty);
    }
    #endregion

    #region Failure
    [TestMethod]
    [DataRow("")]
    [DataRow(null)]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CreateInterfaceWithEmptyOrNullNameFailure(string name)
    {
        var args = new CreateInterfaceEntityArgs(
            name, "id");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateInterfaceWithNameWithSpaceFailure()
    {
        var args = new CreateInterfaceEntityArgs(
            "name with space", "id");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateInterfaceWithNameStartingWithAnotherLetterThanIFailure()
    {
        var args = new CreateInterfaceEntityArgs(
            "aName", "id");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateInterfaceWithNameLongerThan50CharactersFailure()
    {
        var args = new CreateInterfaceEntityArgs(
            "IThisIsANameThatIsLongerThanFiftyCharactersAndShouldFail",
            "Id");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateInterfaceWithNameIncludingSpecialCharactersFailure()
    {
        var args = new CreateInterfaceEntityArgs(
            "IName@",
            "Id");

        _service.Create(args);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateInterfaceWithNameWithReservedWordsFailure()
    {
        var args = new CreateInterfaceEntityArgs(
            "Interface",
            "Id");

        _service.Create(args);
    }
    #endregion
    #endregion

    #region AddMethodSignature
    [TestMethod]
    public void AddMethodSignatureShouldReturnNewMethodSignatureIdWhenValidArgs()
    {
        var interfaceEntityId = Guid.NewGuid().ToString();
        var args = new CreateMethodSignatureEntityArgs("TestMethod", "void");

        _methodSignatureEntityLogicMock
            .Setup(x => x.Create(args, interfaceEntityId))
            .Returns(Guid.NewGuid());

        var result = _service.AddMethodSignature(args, interfaceEntityId);

        result.Should().NotBeEmpty();
        result.Should().NotBe(Guid.Empty);
    }
    #endregion

    #region GetInterfaceByName
    [TestMethod]
    public void GetInterfaceByNameShouldReturnInterfaceWhenExists()
    {
        const string interfaceName = "TestInterface";

        var interfaceEntity = new InterfaceEntity
        {
            Id = Guid.NewGuid(),
            Name = interfaceName
        };

        _interfaceEntityRepositoryMock
            .Setup(x => x.GetInterfaceByName(interfaceName))
            .Returns(interfaceEntity);

        var result = _service.GetInterfaceByName(interfaceName);

        result.Should().NotBeNull();
        result.Name.Should().Be(interfaceEntity.Name);
    }
    #endregion

    #region Delete
    [TestMethod]
    public void DeleteShouldRemoveInterfaceWhenValidId()
    {
        var interfaceEntityId = Guid.NewGuid();
        var interfaceEntity = new InterfaceEntity
        {
            Id = interfaceEntityId,
            Name = "TestInterface",
        };

        _interfaceEntityValidatorMock
            .Setup(x => x.DeleteValidations(interfaceEntityId))
            .Verifiable();

        _interfaceEntityRepositoryMock
            .Setup(x => x.GetById(interfaceEntityId))
            .Returns(interfaceEntity);

        _interfaceEntityRepositoryMock
            .Setup(x => x.Delete(interfaceEntity))
            .Verifiable();

        _service.Delete(interfaceEntityId.ToString());

        _interfaceEntityValidatorMock.Verify();
        _interfaceEntityRepositoryMock.Verify();
    }
    #endregion

    #region GetAll
    [TestMethod]
    public void GetAllShouldReturnAllInterfaceEntities()
    {
        var interfaceEntities = new List<InterfaceEntity>
        {
            new() { Id = Guid.NewGuid(), Name = "ITest1" },
            new() { Id = Guid.NewGuid(), Name = "ITest2" }
        };

        _interfaceEntityRepositoryMock
            .Setup(x => x.GetAllWithNamespace())
            .Returns(interfaceEntities);

        var result = _service.GetAll();

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().Contain(x => x.Name == "ITest1");
        result.Should().Contain(x => x.Name == "ITest2");
    }
    #endregion

    #region GetAllMethodSignatures
    [TestMethod]
    public void GetAllMethodSignaturesShouldReturnAllMethodSignaturesForInterface()
    {
        var interfaceEntityId = Guid.NewGuid().ToString();
        var methodSignatures = new List<MethodSignatureEntity>
        {
            new() { Id = Guid.NewGuid(), Name = "Method1" },
            new() { Id = Guid.NewGuid(), Name = "Method2" }
        };

        _interfaceEntityValidatorMock
            .Setup(x => x.EnsureInterfaceExists(Guid.Parse(interfaceEntityId)))
            .Verifiable();

        _interfaceEntityRepositoryMock
            .Setup(x => x.GetInterfaceByIdWithMethodSignatures(Guid.Parse(interfaceEntityId)))
            .Returns(new InterfaceEntity
            {
                Id = Guid.Parse(interfaceEntityId),
                Name = "TestInterface",
                MethodSignatures = methodSignatures
            });

        var result = _service.GetAllMethodSignatures(interfaceEntityId);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().Contain(x => x.Name == "Method1");
        result.Should().Contain(x => x.Name == "Method2");
    }
    #endregion
}
