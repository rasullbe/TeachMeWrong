using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class ProjectSubmissionUpdateDto
{
    [Url, MaxLength(2048)]
    public string? RepositoryUrl { get; set; }

    [MaxLength(500)]
    public string? ArchiveStorageKey { get; set; }

    public ProjectSubmissionStatus Status { get; set; }
}
