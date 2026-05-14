using CodeSimulator.BusinessLogic;
using CodeSimulator.WebApi.Filters;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Net.Http.Headers;
using Moq;

namespace CodeSimulator.WebApi.Test.Filters;

[TestClass]
public class AuthorizationFilterTest
{
    private Mock<IKeyEntityValidator> _serviceMock = null!;
    private Mock<HttpContext> _httpContextMock = null!;
    private AuthorizationFilterContext _context = null!;
    private AuthorizationFilter _filter = null!;

    [TestInitialize]
    public void SetUp()
    {
        _serviceMock = new Mock<IKeyEntityValidator>(MockBehavior.Strict);
        _httpContextMock = new Mock<HttpContext>();

        var actionContext = new ActionContext
        {
            HttpContext = _httpContextMock.Object,
            RouteData = new RouteData(),
            ActionDescriptor = new ActionDescriptor()
        };

        _context = new AuthorizationFilterContext(actionContext, []);
    }

    [TestMethod]
    public void ShouldReturn401WhenHeaderMissing()
    {
        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary());

        _filter = new AuthorizationFilter(_serviceMock.Object);
        _filter.OnAuthorization(_context);

        var result = _context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    }

    [TestMethod]
    public void ShouldReturn401WhenApiKeyIsInvalid()
    {
        var headers = new HeaderDictionary
        {
            { HeaderNames.Authorization, "INVALID_KEY" }
        };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _serviceMock.Setup(s => s.IsValid("INVALID_KEY")).Returns(false);

        _filter = new AuthorizationFilter(_serviceMock.Object);
        _filter.OnAuthorization(_context);

        var result = _context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    }

    [TestMethod]
    public void ShouldPassWhenApiKeyIsValid()
    {
        var headers = new HeaderDictionary
        {
            { HeaderNames.Authorization, "VALID_KEY" }
        };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _serviceMock.Setup(s => s.IsValid("VALID_KEY")).Returns(true);

        _filter = new AuthorizationFilter(_serviceMock.Object);
        _filter.OnAuthorization(_context);

        _context.Result.Should().BeNull();
    }
}
