namespace MyApi.Domain.Exceptions;

public class PersistenceException(string message, Exception? innerException = null) : ApiException(message)
{
    public Exception? Inner { get; } = innerException;
}
