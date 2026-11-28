using MediatR;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Localization;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ISender Sender { get; }
    protected ICurrentUserService CurrentUser { get; }

    protected ApiControllerBase(ISender sender, ICurrentUserService currentUser)
    {
        Sender = sender;
        CurrentUser = currentUser;
    }

    protected long? TryGetUserId() => CurrentUser.UserId;

    /// <summary>
    /// Explicit locale query parameter wins over Accept-Language. Unsupported values
    /// resolve to the authoritative Russian catalog.
    /// </summary>
    protected string ResolveLocale(string? explicitLocale = null) =>
        RequestLocale.FromHeader(explicitLocale ?? Request.Headers.AcceptLanguage.ToString());

    protected async Task<ActionResult<ApiResponse<T>>> ExecuteAsync<T>(
        IRequest<T> request,
        CancellationToken cancellationToken,
        string message = "Success")
    {
        var result = await Sender.Send(request, cancellationToken);
        return Ok(ApiResponse<T>.Ok(result, message));
    }
}
