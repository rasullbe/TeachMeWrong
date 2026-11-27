using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class AdminAuditLog
{
    public long AdminAuditLogId { get; set; }
    public long? UserId { get; set; }

    [Required]
    public string Action { get; set; } = string.Empty;

    [Required]
    public string EntityType { get; set; } = string.Empty;

    public string? EntityId { get; set; }
    public string? ChangeSummary { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public User? User { get; set; }
}
