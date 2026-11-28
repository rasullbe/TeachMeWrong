using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

/// <summary>
/// Real source code handed to the isolated executor. No repository cloning or
/// fabricated code is performed; omitted code means checks stay Pending.
/// </summary>
public class ProjectCodeSubmissionDto
{
    [Required, MaxLength(40)]
    public string Language { get; set; } = string.Empty;

    [Required, MaxLength(200_000)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(16_384)]
    public string? TestStdin { get; set; }

    [MaxLength(16_384)]
    public string? ExpectedStdout { get; set; }

    [Range(1000, 30_000)]
    public int TimeoutMs { get; set; } = 10_000;
}
