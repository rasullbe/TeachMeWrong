using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Admin.GetAuditLogs;

public sealed record GetAuditLogsQuery(int Count) : IQuery<IReadOnlyList<AdminAuditLog>>;

public sealed class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, IReadOnlyList<AdminAuditLog>>
{
    private readonly IAdminService _service;

    public GetAuditLogsQueryHandler(IAdminService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<AdminAuditLog>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetRecentAuditLogsAsync(request.Count, cancellationToken);
    }
}
