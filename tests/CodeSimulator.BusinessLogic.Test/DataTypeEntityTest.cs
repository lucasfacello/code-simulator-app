using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Exceptions;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test;

[TestClass]
public sealed class DataTypeEntityLogicTest
{
    private Mock<IDataTypeEntityRepository> _dataTypeEntityRepositoryMock = null!;
    private DataTypeEntityLogic _service = null!;

    [TestInitialize]
    public void Initialize()
    {
        _dataTypeEntityRepositoryMock = new Mock<IDataTypeEntityRepository>();
        _service = new DataTypeEntityLogic(_dataTypeEntityRepositoryMock.Object);
    }

    #region Success
    [TestMethod]
    public void GetDataTypeByNameReturnsPrimitiveTypeWhenExists()
    {
        var expected = PredefinedPrimitiveTypeEntities.Int;

        _dataTypeEntityRepositoryMock
            .Setup(r =>
                r.Exists(It.Is<Func<DataTypeEntity, bool>>(f =>
                    f(expected))))
            .Returns(true);

        _dataTypeEntityRepositoryMock
            .Setup(r => r.GetDataTypeByName("int"))
            .Returns(expected);

        var result = _service.GetDataTypeByName("int");

        result.Should().Be(expected);
    }

    [TestMethod]
    public void GetDataTypeByNameReturnsClassTypeWhenExists()
    {
        var expected = new ClassEntity { Id = Guid.NewGuid(), Name = "CustomClass" };

        _dataTypeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<DataTypeEntity, bool>>()))
            .Returns(true);

        _dataTypeEntityRepositoryMock
            .Setup(r => r.GetDataTypeByName("CustomClass"))
            .Returns(expected);

        var result = _service.GetDataTypeByName("CustomClass");

        result.Should().Be(expected);
    }

    [TestMethod]
    public void GetDataTypeByNameWithVoidShouldReturnVoid()
    {
        var expected = PredefinedPrimitiveTypeEntities.Void;

        _dataTypeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<DataTypeEntity, bool>>()))
            .Returns(true);

        _dataTypeEntityRepositoryMock
            .Setup(r => r.GetDataTypeByName("void"))
            .Returns(expected);

        var result = _service.GetDataTypeByNameWithVoid("void");

        result.Should().Be(expected);
    }

    #endregion

    #region Failure

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void GetDataTypeByNameThrowsWhenTypeIsVoid()
    {
        var voidType = PredefinedPrimitiveTypeEntities.Void;

        _dataTypeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<DataTypeEntity, bool>>()))
            .Returns(true);

        _dataTypeEntityRepositoryMock
            .Setup(r => r.GetDataTypeByName("void"))
            .Returns(voidType);

        _service.GetDataTypeByName("void");
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void GetDataTypeByNameWithVoidThrowsWhenTypeDoesNotExist()
    {
        _dataTypeEntityRepositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<DataTypeEntity, bool>>()))
            .Returns(false);

        _service.GetDataTypeByNameWithVoid("unknownType");
    }
    #endregion
}
