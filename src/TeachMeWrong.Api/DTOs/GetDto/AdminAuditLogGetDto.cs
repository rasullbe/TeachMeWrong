namespace TeachMeWrong.Api.DTOs.GetDto;

public class AdminAuditLogGetDto
{
    public long AdminAuditLogId { get; set; }
    public long? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? ChangeSummary { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}
