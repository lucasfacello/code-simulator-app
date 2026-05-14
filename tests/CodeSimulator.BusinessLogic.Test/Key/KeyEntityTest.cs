using CodeSimulator.BusinessLogic.Key.Entities;
using FluentAssertions;

namespace CodeSimulator.BusinessLogic.Test.Key;

[TestClass]
public class KeyEntityTests
{
    [TestMethod]
    public void ApiKeyPropertyShouldGetAndSetCorrectly()
    {
        var entity = new KeyEntity { ApiKey = "123" };
        entity.ApiKey.Should().Be("123");
    }
}
