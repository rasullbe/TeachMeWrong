using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<LanguageTrack> LanguageTracks => Set<LanguageTrack>();
    public DbSet<CourseModule> CourseModules => Set<CourseModule>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<TopicObjective> TopicObjectives => Set<TopicObjective>();
    public DbSet<TopicPrerequisite> TopicPrerequisites => Set<TopicPrerequisite>();
    public DbSet<TopicProgress> TopicProgresses => Set<TopicProgress>();
    public DbSet<LessonMaterial> LessonMaterials => Set<LessonMaterial>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<ExerciseAttempt> ExerciseAttempts => Set<ExerciseAttempt>();
    public DbSet<ExerciseAssessment> ExerciseAssessments => Set<ExerciseAssessment>();
    public DbSet<AssessmentCriterionResult> AssessmentCriterionResults => Set<AssessmentCriterionResult>();
    public DbSet<AssessmentFinding> AssessmentFindings => Set<AssessmentFinding>();
    public DbSet<LearningProject> LearningProjects => Set<LearningProject>();
    public DbSet<ProjectRequirement> ProjectRequirements => Set<ProjectRequirement>();
    public DbSet<ProjectSubmission> ProjectSubmissions => Set<ProjectSubmission>();
    public DbSet<ProjectReview> ProjectReviews => Set<ProjectReview>();
    public DbSet<ProjectFinding> ProjectFindings => Set<ProjectFinding>();
    public DbSet<AutomatedCheckRun> AutomatedCheckRuns => Set<AutomatedCheckRun>();
    public DbSet<AutomatedCheckResult> AutomatedCheckResults => Set<AutomatedCheckResult>();
    public DbSet<FinalProjectEvaluation> FinalProjectEvaluations => Set<FinalProjectEvaluation>();
    public DbSet<FinalCriterionResult> FinalCriterionResults => Set<FinalCriterionResult>();
    public DbSet<Rubric> Rubrics => Set<Rubric>();
    public DbSet<RubricCriterion> RubricCriteria => Set<RubricCriterion>();
    public DbSet<Achievement> Achievements => Set<Achievement>();
    public DbSet<UserAchievement> UserAchievements => Set<UserAchievement>();
    public DbSet<UserLearningDirection> UserLearningDirections => Set<UserLearningDirection>();
    public DbSet<ExperienceAward> ExperienceAwards => Set<ExperienceAward>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<AccountToken> AccountTokens => Set<AccountToken>();
    public DbSet<AiPromptVersion> AiPromptVersions => Set<AiPromptVersion>();
    public DbSet<AiOperationLog> AiOperationLogs => Set<AiOperationLog>();
    public DbSet<UserAiUsageDaily> UserAiUsagesDaily => Set<UserAiUsageDaily>();
    public DbSet<GlobalAiUsage> GlobalAiUsages => Set<GlobalAiUsage>();
    public DbSet<AdminAuditLog> AdminAuditLogs => Set<AdminAuditLog>();
    public DbSet<CodeExecutionRun> CodeExecutionRuns => Set<CodeExecutionRun>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
