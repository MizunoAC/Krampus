namespace Krampus.Application.Exceptions;

public abstract class AppException(string message) : Exception(message);

public sealed class BadRequestException(string message) : AppException(message);
public sealed class UnauthorizedException(string message = "Unauthorized.") : AppException(message);
public sealed class NotFoundException(string message) : AppException(message);
public sealed class ConflictException(string message) : AppException(message);