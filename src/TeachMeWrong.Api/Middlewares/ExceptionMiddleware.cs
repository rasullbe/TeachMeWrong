using System.Globalization;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Exceptions;

namespace TeachMeWrong.Api.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499;
            }
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(ex, "Response already started, unable to write exception response.");
            return;
        }

        var statusCode = StatusCodes.Status500InternalServerError;
        var message = "An internal server error occurred.";
        string? code = null;
        string? retryAfter = null;

        switch (ex)
        {
            case AiQuotaExceededException quotaExceeded:
                statusCode = (int)quotaExceeded.StatusCode;
                message = quotaExceeded.Message;
                code = quotaExceeded.ErrorCode;
                retryAfter = quotaExceeded.RetryAfterSeconds.ToString(CultureInfo.InvariantCulture);
                _logger.LogWarning(quotaExceeded, "AI quota exceeded: {Message}", quotaExceeded.Message);
                break;

            case AppException appEx:
                statusCode = (int)appEx.StatusCode;
                message = appEx.Message;
                code = appEx.ErrorCode ?? appEx.GetType().Name;
                _logger.LogWarning(appEx, "AppException caught: {Message}", appEx.Message);
                break;

            case ArgumentException argEx:
                statusCode = StatusCodes.Status400BadRequest;
                message = argEx.Message;
                code = "ArgumentError";
                _logger.LogWarning(argEx, "ArgumentException: {Message}", argEx.Message);
                break;

            default:
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                break;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        if (retryAfter != null)
        {
            context.Response.Headers["Retry-After"] = retryAfter;
        }

        var response = new ApiErrorResponse
        {
            StatusCode = statusCode,
            Message = message,
            Code = code,
            TraceId = context.TraceIdentifier,
            Timestamp = DateTimeOffset.UtcNow
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
