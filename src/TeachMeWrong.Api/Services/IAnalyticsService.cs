using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.Services;

public interface IAnalyticsService
{
    Task<AnalyticsSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
