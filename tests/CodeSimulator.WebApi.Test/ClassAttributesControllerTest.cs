using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.WebApi.Controllers.Attribute;
using CodeSimulator.WebApi.Controllers.Attribute.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public class ClassAttributesControllerTest
{
    private ClassAttributesController _classAttributeController = null!;
    private Mock<IAttributeEntityLogic> _attributeEntityLogicMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _attributeEntityLogicMock = new Mock<IAttributeEntityLogic>(MockBehavior.Strict);
        _classAttributeController = new ClassAttributesController(
            _attributeEntityLogicMock.Object);
    }

    #region AddAttribute
    [TestMethod]
    public void AddAttributeShouldAddAttributeSuccessfully()
    {
        var classToAddAttribute = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "ClassName",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var request = new CreateAttributeEntityRequestDto
        {
            Name = "TestAttribute",
            DataTypeName = "int",
            Access = "public",
            Scope = "instance"
        };

        var expectedAttribute = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            ClassAssociatedId = classToAddAttribute.Id,
            ClassAssociated = PredefinedClassEntities.Object,
            Access = Accessibility.Public,
            Scope = MemberScope.Instance
        };

        _attributeEntityLogicMock
            .Setup(m => m.Create(It.IsAny<CreateAttributeEntityArgs>(), classToAddAttribute.Name))
            .Returns(expectedAttribute);

        var response = _classAttributeController.AddAttribute(classToAddAttribute.Name, request);

        response.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)response;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<CreateAttributeEntityResponseDto>();
        var responseDto = (CreateAttributeEntityResponseDto)createdResult.Value;
        responseDto.Should().NotBeNull();
        responseDto.Id.Should().Be(expectedAttribute.Id);
    }
    #endregion

    #region GetAllAttributes
    [TestMethod]
    public void GetAllAttributesShouldReturnOkResultWithAttributes()
    {
        var classEntityName = "TestClass";
        var attributes = new List<AttributeEntity>
        {
            new AttributeEntity
            {
                Id = Guid.NewGuid(),
                Name = "Exists",
                DataType = PredefinedPrimitiveTypeEntities.Bool,
                Access = Accessibility.Public,
                Scope = MemberScope.Instance
            },
            new AttributeEntity
            {
                Id = Guid.NewGuid(),
                Name = "Result",
                DataType = PredefinedPrimitiveTypeEntities.Int,
                Access = Accessibility.Private,
                Scope = MemberScope.Static
            }
        };

        _attributeEntityLogicMock
            .Setup(logic => logic.GetAllAttributes(classEntityName))
            .Returns(attributes);

        var result = _classAttributeController.GetAllAttributes(classEntityName);

        result.Should().NotBeNull();
        result.Should().NotBeNull();
        result.Count.Should().Be(2);
        result[0].Name.Should().Be("Exists");
        result[1].Name.Should().Be("Result");
        result[0].Id.Should().NotBeEmpty();
        result[1].Id.Should().NotBeEmpty();
        result[0].DataTypeName.Should().Be(PredefinedPrimitiveTypeEntities.Bool.Name);
        result[1].DataTypeName.Should().Be(PredefinedPrimitiveTypeEntities.Int.Name);
        result[0].Access.Should().Be(Accessibility.Public.ToString());
        result[1].Access.Should().Be(Accessibility.Private.ToString());
        result[0].Scope.Should().Be(MemberScope.Instance.ToString());
        result[1].Scope.Should().Be(MemberScope.Static.ToString());
    }
    #endregion
}
