namespace CodeSimulator.BusinessLogic.Exceptions;

public sealed class EntityNotFoundException(string message)
    : Exception(message)
{
}
