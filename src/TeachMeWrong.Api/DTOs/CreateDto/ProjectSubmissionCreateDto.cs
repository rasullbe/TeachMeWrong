using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class ProjectSubmissionCreateDto
{
    [Range(1, long.MaxValue)]
    public long LearningProjectId { get; set; }

    [Url, MaxLength(2048)]
    public string? RepositoryUrl { get; set; }

    [MaxLength(500)]
    public string? ArchiveStorageKey { get; set; }
}
