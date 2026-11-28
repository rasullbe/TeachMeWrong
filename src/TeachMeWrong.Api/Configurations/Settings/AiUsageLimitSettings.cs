namespace TeachMeWrong.Api.Configurations.Settings;

public class AiUsageLimitSettings
{
    public const string SectionName = "AiUsageLimits";

    public bool Enabled { get; set; } = true;

    // Per user, per UTC day.
    public int FreeAssessmentsPerDay { get; set; } = 20;
    public int FreeLessonGenerationsPerDay { get; set; } = 5;
    public int FreeExplanationsPerDay { get; set; } = 15;
    public int FreeTotalOperationsPerDay { get; set; } = 40;

    // Admins/Owners get higher personal caps but still obey global provider caps.
    public int PrivilegedAssessmentsPerDay { get; set; } = 100;
    public int PrivilegedLessonGenerationsPerDay { get; set; } = 20;
    public int PrivilegedExplanationsPerDay { get; set; } = 60;
    public int PrivilegedTotalOperationsPerDay { get; set; } = 180;

    // Global caps. Whichever threshold is hit first wins.
    public int GlobalAssessmentsPerDay { get; set; } = 150;
    public int GlobalAssessmentTokensPerDay { get; set; } = 180_000;
    public int GlobalAssessmentRequestsPerMinute { get; set; } = 10;
    public int GlobalAssessmentTokensPerMinute { get; set; } = 6_000;

    public int GlobalTeacherRequestsPerDay { get; set; } = 80;
    public int GlobalTeacherTokensPerDay { get; set; } = 120_000;
    public int GlobalTeacherRequestsPerMinute { get; set; } = 5;

    public int RetryAfterSeconds { get; set; } = 60;
}
