using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Admin.GetAnalytics;

public sealed record GetAnalyticsQuery() : IQuery<AnalyticsSummaryDto>;

public sealed class GetAnalyticsQueryHandler : IRequestHandler<GetAnalyticsQuery, AnalyticsSummaryDto>
{
    private readonly IAnalyticsService _service;

    public GetAnalyticsQueryHandler(IAnalyticsService service)
    {
        _service = service;
    }

    public async Task<AnalyticsSummaryDto> Handle(GetAnalyticsQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetSummaryAsync(cancellationToken);
    }
}
