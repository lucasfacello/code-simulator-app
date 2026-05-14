namespace CodeSimulator.BusinessLogic.Exceptions;

public sealed class EntityAlreadyExistsException(string message)
    : Exception(message)
{
}
