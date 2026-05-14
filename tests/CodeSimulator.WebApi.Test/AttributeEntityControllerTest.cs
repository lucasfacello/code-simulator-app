using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.WebApi.Controllers.Attribute;
using CodeSimulator.WebApi.Controllers.Attribute.Models;
using FluentAssertions;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public class AttributeEntityControllerTest
{
    private AttributeEntityController _attributeEntityController = null!;
    private Mock<IAttributeEntityLogic> _attributeEntityLogicMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _attributeEntityLogicMock = new Mock<IAttributeEntityLogic>(MockBehavior.Strict);
        _attributeEntityController = new AttributeEntityController(
            _attributeEntityLogicMock.Object);
    }

    #region GetById
    [TestMethod]
    public void GetAttributeByIdShouldReturnOkResultWhenAttributeExists()
    {
        var attributeId = Guid.NewGuid().ToString();
        var expectedAttributeEntity = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            ClassAssociatedId = Guid.NewGuid(),
            ClassAssociated = new ClassEntity { Id = Guid.NewGuid(), Name = "TestClass" },
            Access = Accessibility.Public,
            Scope = MemberScope.Static
        };

        _attributeEntityLogicMock
            .Setup(m => m.GetById(attributeId))
            .Returns(expectedAttributeEntity);

        var response = _attributeEntityController.GetAttributeById(attributeId);

        response.Should().NotBeNull();
        response.Id.Should().Be(expectedAttributeEntity.Id);
        response.Name.Should().Be(expectedAttributeEntity.Name);
        response.DataTypeName.Should().Be(expectedAttributeEntity.DataType.Name);
        response.Access.Should().Be(expectedAttributeEntity.Access.ToString());
        response.Scope.Should().Be(expectedAttributeEntity.Scope.ToString());
    }
    #endregion

    #region Update
    [TestMethod]
    public void UpdateAttributeShouldReturnOkResultWhenRequestIsValid()
    {
        var request = new CreateAttributeEntityRequestDto
        {
            Name = "NewName",
            DataTypeName = "int",
            Access = "public",
            Scope = "static"
        };

        var classAssociated = new ClassEntity
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            Inheritance = ClassInheritanceType.Abstract,
            BaseClass = PredefinedClassEntities.Object,
            Attributes = []
        };

        var expectedAttributeEntity = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            DataTypeId = PredefinedPrimitiveTypeEntities.Int.Id,
            DataType = PredefinedPrimitiveTypeEntities.Int,
            ClassAssociatedId = classAssociated.Id,
            ClassAssociated = classAssociated,
            Access = Accessibility.Public,
            Scope = MemberScope.Static
        };

        _attributeEntityLogicMock
            .Setup(m => m.Update(It.Is<CreateAttributeEntityArgs>(args =>
                    args.Name == request.Name &&
                    args.DataTypeName == request.DataTypeName &&
                    args.Access == Accessibility.Public &&
                    args.Scope == MemberScope.Static),
                expectedAttributeEntity.Id.ToString()))
            .Returns(expectedAttributeEntity);

        _attributeEntityController.UpdateAttribute(request, expectedAttributeEntity.Id.ToString());

        _attributeEntityLogicMock
            .Verify(m => m.Update(It.Is<CreateAttributeEntityArgs>(args =>
                    args.Name == request.Name &&
                    args.DataTypeName == request.DataTypeName &&
                    args.Access == Accessibility.Public &&
                    args.Scope == MemberScope.Static),
                expectedAttributeEntity.Id.ToString()), Times.Once);
    }
    #endregion

    #region Delete
    [TestMethod]
    public void DeleteAttributeShouldReturnNoContentResultWhenAttributeIsDeleted()
    {
        const string attributeEntityName = "TestAttribute";

        _attributeEntityLogicMock
            .Setup(m => m.Delete(attributeEntityName))
            .Verifiable();

        _attributeEntityController.DeleteAttribute(attributeEntityName);
    }
    #endregion
}
