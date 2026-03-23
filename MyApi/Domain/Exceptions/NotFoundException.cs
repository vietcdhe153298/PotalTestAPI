namespace MyApi.Domain.Exceptions;

public class NotFoundException(string message) : ApiException(message);
