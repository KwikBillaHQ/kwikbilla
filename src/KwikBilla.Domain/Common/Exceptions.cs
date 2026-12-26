namespace KwikBilla.Domain.Common
{
    public abstract class AppException(string message) : Exception(message);
    public class DomainException(string message) : AppException(message);
    public class NotFoundException(string message) : AppException(message);
    public class ConflictException(string message) : AppException(message);
    public class ForbiddenException(string message) : AppException(message);
    public class ExternalServiceException(string message) : AppException(message);
    public class UnauthorizedException(string message) : AppException(message);
}