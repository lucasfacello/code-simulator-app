using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.Interface.Validator;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using CodeSimulator.Repository.Abstractions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Interface;

[TestClass]
public class InterfaceEntityValidatorTest
{
    private Mock<IInterfaceEntityRepository> _interfaceRepositoryMock = null!;
    private Mock<IRepository<AttributeEntity>> _attributeRepositoryMock = null!;
    private Mock<IMethodSignatureEntityRepository> _methodSignatureRepositoryMock = null!;
    private Mock<IMethodImplementationEntityRepository> _methodImplementationRepositoryMock = null!;
    private Mock<INamespaceEntityRepository> _namespaceRepositoryMock = null!;
    private InterfaceEntityValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _interfaceRepositoryMock = new Mock<IInterfaceEntityRepository>();
        _attributeRepositoryMock = new Mock<IRepository<AttributeEntity>>();
        _methodSignatureRepositoryMock = new Mock<IMethodSignatureEntityRepository>();
        _methodImplementationRepositoryMock = new Mock<IMethodImplementationEntityRepository>();
        _namespaceRepositoryMock = new Mock<INamespaceEntityRepository>();
        _validator = new InterfaceEntityValidator(_interfaceRepositoryMock.Object,
            _attributeRepositoryMock.Object, _methodSignatureRepositoryMock.Object,
            _methodImplementationRepositoryMock.Object, _namespaceRepositoryMock.Object);
    }

    #region CreateValidations
    #region Success
    [TestMethod]
    public void CreateValidationsShouldPassWhenNameIsUniqueAndNamespaceExists()
    {
        var baseNamespaceName = PredefinedNamespaceEntities.System.Name;
        var args = new CreateInterfaceEntityArgs("IMyInterface", baseNamespaceName);

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<InterfaceEntity, bool>>(predicate =>
                !predicate(new InterfaceEntity { Name = args.Name }))))
            .Returns(false);

        _namespaceRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                predicate(new NamespaceEntity { Name = baseNamespaceName }))))
            .Returns(true);

        _validator.CreateValidations(args);
    }

    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityAlreadyExistsException))]
    public void CreateValidationsShouldThrowWhenInterfaceWithSameNameExists()
    {
        var baseNamespaceName = PredefinedNamespaceEntities.System.Name;
        var args = new CreateInterfaceEntityArgs("IMyInterface", baseNamespaceName);

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<InterfaceEntity, bool>>(predicate =>
                predicate(new InterfaceEntity { Name = args.Name }))))
            .Returns(true);

        _validator.CreateValidations(args);
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void CreateValidationsShouldThrowWhenBaseNamespaceDoesNotExist()
    {
        var baseNamespaceName = PredefinedNamespaceEntities.System.Name;
        var args = new CreateInterfaceEntityArgs("IMyInterface", baseNamespaceName);

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<InterfaceEntity, bool>>(predicate =>
                !predicate(new InterfaceEntity { Name = args.Name }))))
            .Returns(false);

        _namespaceRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<NamespaceEntity, bool>>(predicate =>
                !predicate(new NamespaceEntity { Name = baseNamespaceName }))))
            .Returns(false);

        _validator.CreateValidations(args);
    }
    #endregion
    #endregion

    #region DeleteValidations
    #region Success
    [TestMethod]
    public void DeleteValidationsShouldPassWhenInterfaceIsNotUsedAnywhere()
    {
        var interfaceId = Guid.NewGuid();

        var interfaceEntity = new InterfaceEntity
        {
            Id = interfaceId,
            Name = "ITest",
            MethodSignatures = []
        };

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.Is<Func<InterfaceEntity, bool>>(predicate =>
                    predicate(interfaceEntity))))
            .Returns(true);

        _interfaceRepositoryMock
            .Setup(r => r.IsInterfaceInheritedByAnyClass(interfaceId))
            .Returns(false);

        _interfaceRepositoryMock
            .Setup(r => r.GetInterfaceByIdWithMethodSignatures(interfaceId))
            .Returns(interfaceEntity);

        _attributeRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetAllWithParameters())
            .Returns([]);

        _methodImplementationRepositoryMock
            .Setup(r => r.GetAllMethodsWithLocalVariables())
            .Returns([]);

        _validator.DeleteValidations(interfaceId);
    }
    #endregion

    #region Failure
    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void DeleteValidationsShouldThrowWhenInterfaceDoesNotExist()
    {
        var interfaceId = Guid.NewGuid();

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(false);

        _validator.DeleteValidations(interfaceId);
    }

    [TestMethod]
    [ExpectedException(typeof(BusinessLogicException))]
    public void DeleteValidationsShouldThrowWhenInterfaceIsBeingInherited()
    {
        var interfaceId = Guid.NewGuid();

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _interfaceRepositoryMock
            .Setup(r => r.IsInterfaceInheritedByAnyClass(interfaceId))
            .Returns(true);

        _validator.DeleteValidations(interfaceId);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenInterfaceIsUsedAsAttributeType()
    {
        var interfaceId = Guid.NewGuid();

        var interfaceEntity = new InterfaceEntity
        {
            Id = interfaceId,
            Name = "ITest"
        };

        var classEntity = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "MyClass"
        };

        var attributeEntity = new AttributeEntity
        {
            Name = "myAttr",
            DataTypeId = interfaceId,
            ClassAssociated = classEntity
        };

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _interfaceRepositoryMock
            .Setup(r => r.IsInterfaceInheritedByAnyClass(interfaceId))
            .Returns(false);

        _interfaceRepositoryMock
            .Setup(r => r.GetInterfaceByIdWithMethodSignatures(interfaceId))
            .Returns(interfaceEntity);

        _attributeRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([attributeEntity]);

        _validator.DeleteValidations(interfaceId);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenInterfaceIsUsedAsMethodReturn()
    {
        var interfaceId = Guid.NewGuid();

        var interfaceEntity = new InterfaceEntity
        {
            Id = interfaceId,
            Name = "ITest",
            MethodSignatures = []
        };

        var method = new MethodSignatureEntity
        {
            Name = "GetITest",
            ReturnTypeId = interfaceId,
            Parameters = []
        };

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _interfaceRepositoryMock
            .Setup(r => r.IsInterfaceInheritedByAnyClass(interfaceId))
            .Returns(false);

        _attributeRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _interfaceRepositoryMock
            .Setup(r => r.GetInterfaceByIdWithMethodSignatures(interfaceId))
            .Returns(interfaceEntity);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([method]);

        _validator.DeleteValidations(interfaceId);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenInterfaceIsUsedAsParameterType()
    {
        var interfaceId = Guid.NewGuid();

        var interfaceEntity = new InterfaceEntity
        {
            Id = interfaceId,
            Name = "ITest",
            MethodSignatures = []
        };

        var parameter = new ParameterEntity
        {
            Name = "input",
            DataTypeId = interfaceId
        };

        var method = new MethodSignatureEntity
        {
            Name = "Process",
            Parameters = [parameter]
        };

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _interfaceRepositoryMock
            .Setup(r => r.IsInterfaceInheritedByAnyClass(interfaceId))
            .Returns(false);

        _interfaceRepositoryMock
            .Setup(r => r.GetInterfaceByIdWithMethodSignatures(interfaceId))
            .Returns(interfaceEntity);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetAllWithParameters())
            .Returns([method]);

        _attributeRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _validator.DeleteValidations(interfaceId);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DeleteValidationsShouldThrowWhenInterfaceIsUsedAsLocalVariableType()
    {
        var interfaceId = Guid.NewGuid();

        var interfaceEntity = new InterfaceEntity
        {
            Id = interfaceId,
            Name = "ITest",
            MethodSignatures = []
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = new MethodSignatureEntity { Name = "DoSomething" },
            LocalVariables = [new LocalVariableEntity
            {
                Name = "local",
                DataTypeId = interfaceId
            }

            ]
        };

        _interfaceRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<InterfaceEntity, bool>>()))
            .Returns(true);

        _interfaceRepositoryMock
            .Setup(r => r.IsInterfaceInheritedByAnyClass(interfaceId))
            .Returns(false);

        _interfaceRepositoryMock
            .Setup(r => r.GetInterfaceByIdWithMethodSignatures(interfaceId))
            .Returns(interfaceEntity);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _methodSignatureRepositoryMock
            .Setup(r => r.GetAllWithParameters())
            .Returns([]);

        _attributeRepositoryMock
            .Setup(r => r.GetAll())
            .Returns([]);

        _methodImplementationRepositoryMock
            .Setup(r => r.GetAllMethodsWithLocalVariables())
            .Returns([method]);

        _validator.DeleteValidations(interfaceId);
    }
    #endregion
    #endregion
}
