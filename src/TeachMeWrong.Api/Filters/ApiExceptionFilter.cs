using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Exceptions;

namespace TeachMeWrong.Api.Filters;

/// <summary>
/// Global MVC filter: maps domain exceptions to JSON responses and marks them handled.
/// The outer <see cref="Middlewares.ExceptionMiddleware"/> remains the safety net.
/// </summary>
public sealed class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.ExceptionHandled)
        {
            return;
        }

        var ex = context.Exception;

        if (ex is OperationCanceledException && context.HttpContext.RequestAborted.IsCancellationRequested)
        {
            context.Result = new StatusCodeResult(499);
            context.ExceptionHandled = true;
            return;
        }

        var (status, message, code) = Map(ex);

        if (ex is AiQuotaExceededException quotaExceeded && !context.HttpContext.Response.HasStarted)
        {
            context.HttpContext.Response.Headers["Retry-After"] =
                quotaExceeded.RetryAfterSeconds.ToString(CultureInfo.InvariantCulture);
        }

        if (status >= 500)
        {
            _logger.LogError(ex, "Unhandled error on {Method} {Path}",
                context.HttpContext.Request.Method,
                context.HttpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning(ex, "Handled {Status} on {Method} {Path}",
                status,
                context.HttpContext.Request.Method,
                context.HttpContext.Request.Path);
        }

        var body = new ApiErrorResponse
        {
            StatusCode = status,
            Message = message,
            Code = code,
            TraceId = context.HttpContext.TraceIdentifier,
            Timestamp = DateTimeOffset.UtcNow
        };

        context.Result = new ObjectResult(body) { StatusCode = status };
        context.ExceptionHandled = true;
    }

    private static (int Status, string Message, string? Code) Map(Exception ex) => ex switch
    {
        AppException appEx => ((int)appEx.StatusCode, appEx.Message, appEx.ErrorCode ?? appEx.GetType().Name),
        ArgumentException argEx => (StatusCodes.Status400BadRequest, argEx.Message, "ArgumentError"),
        OperationCanceledException => (499, "Request was cancelled.", null),
        _ => (StatusCodes.Status500InternalServerError, "An internal server error occurred.", null)
    };
}
