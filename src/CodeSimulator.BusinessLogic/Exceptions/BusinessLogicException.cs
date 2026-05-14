namespace CodeSimulator.BusinessLogic.Exceptions;

public sealed class BusinessLogicException(string message, Exception? innerException = null)
    : Exception(message, innerException)
{
}
