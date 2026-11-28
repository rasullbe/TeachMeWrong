using System.Net;

namespace TeachMeWrong.Api.Exceptions;

public class AppException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public object? Errors { get; }
    public string? ErrorCode { get; }

    public AppException(
        string message,
        HttpStatusCode statusCode = HttpStatusCode.BadRequest,
        object? errors = null,
        string? errorCode = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
        ErrorCode = errorCode;
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string resourceName, object key)
        : base($"{resourceName} with key '{key}' was not found.", HttpStatusCode.NotFound)
    {
    }

    public NotFoundException(string message)
        : base(message, HttpStatusCode.NotFound)
    {
    }
}

public class ValidationException : AppException
{
    public ValidationException(string message, object? errors = null)
        : base(message, HttpStatusCode.BadRequest, errors)
    {
    }
}

public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, HttpStatusCode.Conflict)
    {
    }
}

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Unauthorized access.")
        : base(message, HttpStatusCode.Unauthorized)
    {
    }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You do not have permission to perform this action.")
        : base(message, HttpStatusCode.Forbidden)
    {
    }
}

public sealed class AiQuotaExceededException : AppException
{
    public int RetryAfterSeconds { get; }

    public AiQuotaExceededException(string message, int retryAfterSeconds, object? details = null)
        : base(message, HttpStatusCode.TooManyRequests, details, "AI_QUOTA_EXCEEDED")
    {
        RetryAfterSeconds = Math.Max(1, retryAfterSeconds);
    }
}
