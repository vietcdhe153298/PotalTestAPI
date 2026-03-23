namespace MyApi.Domain.Exceptions;

public class ValidationException(string message) : ApiException(message);
