using System.Net;
using CodeSimulator.BusinessLogic.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CodeSimulator.WebApi.Filters;

public sealed class ExceptionFilter
    : IExceptionFilter
{
    private readonly Dictionary<Type, Func<Exception, IActionResult>> _errors = new()
    {
        {
            typeof(ArgumentNullException),
            (Exception exception) =>
            {
                var concreteException = (ArgumentNullException)exception;

                var message = concreteException.Message;
                var parameterTag = $"(Parameter '{concreteException.ParamName}')";

                if(!string.IsNullOrEmpty(concreteException.ParamName) && message.Contains(parameterTag))
                {
                    message = message.Replace(parameterTag, " ").Trim();
                }

                return new ObjectResult(new
                {
                    InnerCode = "InvalidArgument",
                    Message = message,
                    Argument = concreteException.ParamName
                })
                {
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }
        },
        {
            typeof(ArgumentException),
            (Exception exception) =>
            {
                var concreteException = (ArgumentException)exception;
                return new ObjectResult(new
                {
                    InnerCode = "InvalidArgument",
                    Message = concreteException.Message
                })
                {
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }
        },
        {
            typeof(ArgumentOutOfRangeException),
            exception =>
            {
                var concreteException = (ArgumentOutOfRangeException)exception;
                return new ObjectResult(new
                {
                    InnerCode = "InvalidArgument",
                    Message = concreteException.Message
                })
                {
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }
        },
        {
            typeof(EntityNotFoundException),
            (Exception exception) =>
            {
                var concreteException = (EntityNotFoundException)exception;
                return new ObjectResult(new
                {
                    InnerCode = "ClassNotFound",
                    Message = concreteException.Message,
                })
                {
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }
        },
        {
            typeof(EntityAlreadyExistsException),
            (Exception exception) =>
            {
                var concreteException = (EntityAlreadyExistsException)exception;
                return new ObjectResult(new
                {
                    InnerCode = "ClassAlreadyExists",
                    Message = concreteException.Message
                })
                {
                    StatusCode = (int)HttpStatusCode.Conflict
                };
            }
        },
        {
            typeof(InvalidOperationException),
            (Exception exception) =>
            {
                var concreteException = (InvalidOperationException)exception;
                return new ObjectResult(new
                {
                    InnerCode = "InvalidOperation",
                    Message = concreteException.Message
                })
                {
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }
        },
        {
            typeof(BusinessLogicException),
            (Exception exception) =>
            {
                var concreteException = (BusinessLogicException)exception;
                return new ObjectResult(new
                {
                    InnerCode = "InvalidOperation",
                    Message = concreteException.Message
                })
                {
                    StatusCode = (int)HttpStatusCode.Conflict
                };
            }
        }
    };

    public void OnException(ExceptionContext context)
    {
        var response = _errors.GetValueOrDefault(context.Exception.GetType());

        if(response == null)
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "InternalError",
                Message = "There was an error when processing the request"
            })
            {
                StatusCode = (int)HttpStatusCode.InternalServerError
            };
            return;
        }

        context.Result = response(context.Exception);
    }
}
