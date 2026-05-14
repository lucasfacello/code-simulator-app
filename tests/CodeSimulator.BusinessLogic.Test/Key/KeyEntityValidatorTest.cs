using CodeSimulator.BusinessLogic.Key;
using CodeSimulator.BusinessLogic.Key.Entities;
using CodeSimulator.Repository.Abstractions;
using FluentAssertions;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Key;

[TestClass]
public class KeyEntityValidatorTests
{
    private Mock<IRepository<KeyEntity>> _repositoryMock = null!;
    private IKeyEntityValidator _validator = null!;

    [TestInitialize]
    public void SetUp()
    {
        _repositoryMock = new Mock<IRepository<KeyEntity>>(MockBehavior.Strict);
        _validator = new KeyEntityValidator(_repositoryMock.Object);
    }

    [TestMethod]
    public void IsValidShouldReturnFalseWhenKeyIsNull()
    {
        var result = _validator.IsValid(null!);
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsValidShouldReturnFalseWhenKeyIsEmpty()
    {
        var result = _validator.IsValid(string.Empty);
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsValidShouldReturnFalseWhenKeyIsWhitespace()
    {
        var result = _validator.IsValid("   ");
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsValidShouldReturnFalseWhenKeyIsNotFound()
    {
        const string key = "invalid-key";

        _repositoryMock
            .Setup(r => r.Exists(It.IsAny<Func<KeyEntity, bool>>()))
            .Returns((Func<KeyEntity, bool> predicate) => predicate(new KeyEntity { ApiKey = "wrong-key" }));

        var result = _validator.IsValid(key);
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsValidShouldReturnTrueWhenKeyExists()
    {
        const string key = "valid-key";

        _repositoryMock
            .Setup(r => r.Exists(It.Is<Func<KeyEntity, bool>>(predicate =>
                predicate(new KeyEntity { ApiKey = key }))))
            .Returns(true);

        var result = _validator.IsValid(key);
        result.Should().BeTrue();
    }
}
