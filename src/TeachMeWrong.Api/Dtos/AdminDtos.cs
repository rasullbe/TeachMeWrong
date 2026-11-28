using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Dtos;

public class AnalyticsSummaryDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalTracks { get; set; }
    public int TotalExercisesCompleted { get; set; }
    public int TotalProjectsSubmitted { get; set; }
    public decimal ProjectPassRatePercentage { get; set; }
    public decimal AverageExerciseScore { get; set; }
    public int TotalAiOperations { get; set; }
    public decimal TotalAiCostUsd { get; set; }
    public List<TrackCompletionStatDto> TrackStats { get; set; } = [];
}

public class TrackCompletionStatDto
{
    public string TrackName { get; set; } = string.Empty;
    public Languages Language { get; set; }
    public int TotalTopics { get; set; }
    public int EnrolledUsers { get; set; }
    public decimal CompletionRate { get; set; }
}

public class CreatePromptVersionDto
{
    public PromptAgentType AgentType { get; set; }

    [Required, MinLength(20), MaxLength(20000)]
    public string Instructions { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ChangeSummary { get; set; }
    public bool SetActive { get; set; } = true;
}
