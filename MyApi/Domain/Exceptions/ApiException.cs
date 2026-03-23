namespace MyApi.Domain.Exceptions;

public abstract class ApiException(string message) : Exception(message);
