using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using CodeSimulator.WebApi.Controllers.Method;
using CodeSimulator.WebApi.Controllers.Method.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public sealed class ClassMethodImplementationsControllerTest
{
    private ClassMethodImplementationsController _classMethodImplementationsController = null!;
    private Mock<IMethodImplementationEntityLogic> _methodEntityLogicMock = null!;

    [TestInitialize]
    public void Initialize()
    {
        _methodEntityLogicMock = new Mock<IMethodImplementationEntityLogic>(MockBehavior.Strict);
        _classMethodImplementationsController = new ClassMethodImplementationsController(
            _methodEntityLogicMock.Object);
    }

    #region CreateMethod

    [TestMethod]
    public void CreateMethodShouldReturnCreatedResultWhenRequestIsValid()
    {
        var classToAddMethod = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object,
        };

        var request = new CreateMethodImplementationEntityRequestDto
        {
            Name = "TestMethod",
            InheritanceType = "Abstract",
            ReturnTypeName = "int",
            Access = "public",
            Scope = "instance"
        };

        var methodSignature = new MethodSignatureEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            ReturnType = PredefinedPrimitiveTypeEntities.Int
        };

        var expectedMethodEntity = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            Access = Accessibility.Public,
            ClassAssociatedId = classToAddMethod.Id,
            ClassAssociated = classToAddMethod,
            InheritanceType = MethodInheritanceType.Abstract,
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature
        };
        _methodEntityLogicMock
            .Setup(m => m.Create(It.IsAny<CreateMethodImplementationEntityArgs>(), classToAddMethod.Name))
            .Returns(expectedMethodEntity);

        var response = _classMethodImplementationsController.AddMethod(classToAddMethod.Name, request);

        response.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)response;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<CreateMethodImplementationEntityResponseDto>();
        var responseDto = (CreateMethodImplementationEntityResponseDto)createdResult.Value;
        responseDto.Should().NotBeNull();
        responseDto.MethodImplementationId.Should().Be(expectedMethodEntity.Id);
    }
    #endregion

    #region GetAllMethods
    [TestMethod]
    public void GetAllMethodsShouldReturnOkResultWithMethods()
    {
        const string classEntityName = "TestClass";
        var methods = new List<MethodImplementationEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                MethodSignature = new MethodSignatureEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "DoSomething",
                    ReturnTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
                    ReturnType = PredefinedPrimitiveTypeEntities.Int,
                    Parameters =
                    [
                        new ParameterEntity
                        {
                            Id = Guid.NewGuid(),
                            Name = "param1",
                            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
                            DataType = PredefinedPrimitiveTypeEntities.Int
                        }

                    ]
                },
                Access = Accessibility.Public,
                InheritanceType = MethodInheritanceType.Abstract,
                Scope = MemberScope.Instance
            },
            new()
            {
                Id = Guid.NewGuid(),
                MethodSignature = new MethodSignatureEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "DoSomething2",
                    ReturnTypeId = PredefinedPrimitiveTypeEntities.Bool.Id,
                    ReturnType = PredefinedPrimitiveTypeEntities.Bool
                },
                Access = Accessibility.Private,
                InheritanceType = MethodInheritanceType.Regular,
                Scope = MemberScope.Instance
            }
        };

        _methodEntityLogicMock
            .Setup(logic => logic.GetAllMethods(classEntityName))
            .Returns(methods);

        var result = _classMethodImplementationsController.GetAllMethods(classEntityName);

        result.Should().NotBeNull();
        result.Should().NotBeNull();
        result.Count.Should().Be(2);
        result[0].Name.Should().Be("DoSomething");
        result[1].Name.Should().Be("DoSomething2");
        result[0].MethodSignatureId.Should().NotBeEmpty();
        result[1].MethodSignatureId.Should().NotBeEmpty();
        result[0].MethodImplementationId.Should().NotBeEmpty();
        result[1].MethodImplementationId.Should().NotBeEmpty();
        result[0].ReturnTypeName.Should().Be(PredefinedPrimitiveTypeEntities.Int.Name);
        result[1].ReturnTypeName.Should().Be(PredefinedPrimitiveTypeEntities.Bool.Name);
        result[0].InheritanceType.Should().Be(MethodInheritanceType.Abstract.ToString());
        result[1].InheritanceType.Should().Be(MethodInheritanceType.Regular.ToString());
        result[0].Access.Should().Be(Accessibility.Public.ToString());
        result[1].Access.Should().Be(Accessibility.Private.ToString());
        result[0].Scope.Should().Be(MemberScope.Instance.ToString());
        result[1].Scope.Should().Be(MemberScope.Instance.ToString());
        result[0].Parameters.Should().NotBeNull();
        result[0].Parameters.Count.Should().Be(1);
    }
    #endregion
}
