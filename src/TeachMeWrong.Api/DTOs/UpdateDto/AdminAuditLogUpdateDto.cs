using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class AdminAuditLogUpdateDto
{
    [Required, MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string EntityType { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? EntityId { get; set; }

    [MaxLength(5000)]
    public string? ChangeSummary { get; set; }
}
