using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Dtos;

public class GenerateLessonRequestDto
{
    [Required]
    public long TopicId { get; set; }
    public string? PreferredStyle { get; set; }
}

public class GenerateLessonResponseDto
{
    public long TopicId { get; set; }
    public string TopicTitle { get; set; } = string.Empty;
    public string Introduction { get; set; } = string.Empty;
    public string Theory { get; set; } = string.Empty;
    public string Syntax { get; set; } = string.Empty;
    public string CodeExamples { get; set; } = string.Empty;
    public string PracticalApplication { get; set; } = string.Empty;
    public string CommonPitfalls { get; set; } = string.Empty;
    public string IntentionalMistakeChallenge { get; set; } = string.Empty;
    public string VerificationQuestions { get; set; } = string.Empty;
    public DateTimeOffset GeneratedAt { get; set; }
}

public class EvaluateAttemptRequestDto
{
    [Required]
    public long ExerciseId { get; set; }

    [Required, MinLength(1), MaxLength(12000)]
    public string StudentResponse { get; set; } = string.Empty;
}

public class EvaluateAttemptResponseDto
{
    public long ExerciseAttemptId { get; set; }
    public decimal Score { get; set; }
    public bool Passed { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public List<CriterionEvaluationDto> CriterionResults { get; set; } = [];
    public List<FindingDto> Findings { get; set; } = [];
}

public class CriterionEvaluationDto
{
    public string CriterionName { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public decimal MaxScore { get; set; }
    public string? Feedback { get; set; }
}

public class FindingDto
{
    public FindingSeverity Severity { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string? SuggestedFix { get; set; }
}
