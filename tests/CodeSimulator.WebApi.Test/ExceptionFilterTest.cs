using System.Net;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.WebApi.Filters;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public sealed class ExceptionFilterTest
{
    private ExceptionContext _context = null!;
    private readonly ExceptionFilter _attribute;

    public ExceptionFilterTest()
    {
        _attribute = new ExceptionFilter();
    }

    [TestInitialize]
    public void Initialize()
    {
        _context = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            []);
    }

    #region Generic Exception Tests
    [TestMethod]
    public void UnregisteredExceptionReturnsInternalServerError()
    {
        _context.Exception = new Exception("Excepcion no registrada");

        _attribute.OnException(_context);

        var respuesta = _context.Result as ObjectResult;

        respuesta.Should().NotBeNull();
        respuesta.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);

        respuesta.Value.GetType().GetProperty("InnerCode").GetValue(respuesta.Value)
            .ToString().Should().Be("InternalError");
        respuesta.Value.GetType().GetProperty("Message").GetValue(respuesta.Value)
            .ToString().Should().Be("There was an error when processing the request");
    }
    #endregion

    #region Specific Exception Tests
    [TestMethod]
    public void ArgumentNullExceptionRespondeBadRequest()
    {
        _context.Exception = new ArgumentNullException("name", "Name must not be null or empty.");

        _attribute.OnException(_context);

        var respuesta = _context.Result as ObjectResult;

        respuesta.Should().NotBeNull();
        respuesta.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);

        var value = respuesta.Value;

        value.GetType().GetProperty("InnerCode").GetValue(value)
            .ToString().Should().Be("InvalidArgument");
        value.GetType().GetProperty("Message").GetValue(value)
            .ToString().Should().Be("Name must not be null or empty.");
        value.GetType().GetProperty("Argument").GetValue(value)
            .ToString().Should().Be("name");
    }

    [TestMethod]
    public void ArgumentExceptionRespondeBadRequest()
    {
        _context.Exception = new ArgumentException("Mensaje de prueba");

        _attribute.OnException(_context);

        var respuesta = _context.Result as ObjectResult;

        respuesta.Should().NotBeNull();
        respuesta.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);

        respuesta.Value.GetType().GetProperty("InnerCode").GetValue(respuesta.Value)
            .ToString().Should().Be("InvalidArgument");
        respuesta.Value.GetType().GetProperty("Message").GetValue(respuesta.Value)
            .ToString().Should().Be("Mensaje de prueba");
    }

    [TestMethod]
    public void ArgumentOutOfRangeExceptionRespondeBadRequest()
    {
        const string mensaje = "Data type with name 'foo' does not exist.";
        _context.Exception = new ArgumentOutOfRangeException(
            paramName: null,
            message: mensaje);

        _attribute.OnException(_context);

        var respuesta = _context.Result as ObjectResult;
        respuesta.Should().NotBeNull();
        respuesta.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);

        var value = respuesta.Value;
        value.GetType().GetProperty("InnerCode").GetValue(value)
            .Should().Be("InvalidArgument");
        value.GetType().GetProperty("Message").GetValue(value)
            .Should().Be(mensaje);
    }

    [TestMethod]
    public void EntityNotFoundExceptionRespondeNotFound()
    {
        _context.Exception = new EntityNotFoundException("Mensaje de prueba");

        _attribute.OnException(_context);

        var respuesta = _context.Result as ObjectResult;

        respuesta.Should().NotBeNull();
        respuesta.StatusCode.Should().Be((int)HttpStatusCode.NotFound);

        respuesta.Value.GetType().GetProperty("InnerCode").GetValue(respuesta.Value)
            .ToString().Should().Be("ClassNotFound");
        respuesta.Value.GetType().GetProperty("Message").GetValue(respuesta.Value)
            .ToString().Should().Be("Mensaje de prueba");
    }

    [TestMethod]
    public void EntityAlreadyExistsExceptionRespondeConflict()
    {
        _context.Exception = new EntityAlreadyExistsException("Mensaje de prueba");

        _attribute.OnException(_context);

        var respuesta = _context.Result as ObjectResult;

        respuesta.Should().NotBeNull();
        respuesta.StatusCode.Should().Be((int)HttpStatusCode.Conflict);

        respuesta.Value.GetType().GetProperty("InnerCode").GetValue(respuesta.Value)
            .ToString().Should().Be("ClassAlreadyExists");
        respuesta.Value.GetType().GetProperty("Message").GetValue(respuesta.Value)
            .ToString().Should().Be("Mensaje de prueba");
    }

    [TestMethod]
    public void InvalidOperationExceptionRespondeConflict()
    {
        _context.Exception = new InvalidOperationException("Mensaje de prueba");

        _attribute.OnException(_context);

        var respuesta = _context.Result as ObjectResult;

        respuesta.Should().NotBeNull();
        respuesta.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);

        respuesta.Value.GetType().GetProperty("InnerCode").GetValue(respuesta.Value).ToString()
            .Should().Be("InvalidOperation");
        respuesta.Value.GetType().GetProperty("Message").GetValue(respuesta.Value).ToString()
            .Should().Be("Mensaje de prueba");
    }

    [TestMethod]
    public void BusinessLogicExceptionRespondeConflict()
    {
        _context.Exception = new BusinessLogicException("Mensaje de prueba");

        _attribute.OnException(_context);

        var respuesta = _context.Result as ObjectResult;

        respuesta.Should().NotBeNull();
        respuesta.StatusCode.Should().Be((int)HttpStatusCode.Conflict);

        respuesta.Value.GetType().GetProperty("InnerCode").GetValue(respuesta.Value).ToString()
            .Should().Be("InvalidOperation");
        respuesta.Value.GetType().GetProperty("Message").GetValue(respuesta.Value).ToString()
            .Should().Be("Mensaje de prueba");
    }
    #endregion
}
