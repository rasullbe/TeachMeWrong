using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.LearningPath;
using TeachMeWrong.Api.Localization;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Data;

public static class DbInitializer
{
    private const string LegacyExercisePromptPrefix = "Analyze the provided explanation and code for ";
    private const string InventedObjectivePrefix = "Master key concepts and avoid pitfalls in ";

    private static string BuildExercisePrompt(string topicTitle) =>
        $"Using only the authoritative scope of '{topicTitle}', identify one concrete incorrect claim or common misconception. " +
        "State the mistaken claim, explain why it is wrong, give a corrected version, and name the principle that confirms the correction. " +
        "Answer format: 1. Mistake. 2. Correction. 3. Why it matters. " +
        "Do not rely on topics outside the current lesson scope.";

    private static string BuildExercisePrompt(
        string topicTitle,
        string moduleTitle,
        string languageVersion,
        IReadOnlyList<string> technologyStack)
    {
        var stack = technologyStack.Count == 0 ? "the configured technology stack" : string.Join(", ", technologyStack);
        return $"Within the official module '{moduleTitle}', analyse the topic '{topicTitle}' " +
               $"as it applies to {languageVersion} with {stack}. Identify one concrete incorrect claim or common misconception. " +
               "State the mistaken claim, explain why it is wrong, give a corrected version, and name the principle that confirms the correction. " +
               "Answer format: 1. Mistake. 2. Correction. 3. Why it matters. " +
               "Stay inside the lesson scope. Correct alternatives are accepted.";
    }

    private static string BuildPracticePrompt(
        string topicTitle,
        string moduleTitle,
        string languageVersion,
        IReadOnlyList<string> technologyStack)
    {
        var stack = technologyStack.Count == 0 ? "the configured technology stack" : string.Join(", ", technologyStack);
        return $"Within the official module '{moduleTitle}', apply the topic '{topicTitle}' to a small task " +
               $"valid for {languageVersion} with {stack}. Provide code or precise executable steps, state the expected result, " +
               "and explain why the approach is correct for this topic. " +
               "Stay inside the lesson scope. Equivalent correct solutions are accepted.";
    }

    private static string BuildKnowledgeCheckPrompt(
        string topicTitle,
        string moduleTitle,
        string languageVersion,
        IReadOnlyList<string> technologyStack)
    {
        var stack = technologyStack.Count == 0 ? "the configured technology stack" : string.Join(", ", technologyStack);
        return $"Without relying on memorized wording, explain '{topicTitle}' from the official module '{moduleTitle}' " +
               $"as it applies to {languageVersion} with {stack}. Show the precise boundary of this topic using only concepts " +
               "introduced up to and including this topic. Do not describe or assume any later topic. " +
               "Then name one misunderstanding your explanation prevents. " +
               "Equivalent wording is correct when the meaning is accurate.";
    }

    private static int DifficultyForOrder(int order) => Math.Clamp(1 + (order - 1) / 50, 1, 5);

    public static async Task SeedAsync(
        AppDbContext db,
        ILogger logger,
        SeedAdminSettings seedAdmin,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Seeding initial database state...");

        // 1. Seed super admin from configuration (secret file / env), never hardcoded.
        var adminEmail = seedAdmin.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var adminPassword = seedAdmin.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            adminEmail.StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning("SeedAdmin:Email is not configured. Skipping super admin seeding.");
            return;
        }

        if (adminPassword.StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase) ||
            adminPassword.Length < 12)
        {
            throw new InvalidOperationException(
                "SeedAdmin:Password must be a real password of at least 12 characters.");
        }

        var adminRole = string.IsNullOrWhiteSpace(seedAdmin.Role)
            ? Roles.Owner.ToString()
            : seedAdmin.Role;

        if (!Enum.TryParse<Roles>(adminRole, ignoreCase: true, out var parsedRole))
        {
            throw new InvalidOperationException($"SeedAdmin:Role '{adminRole}' is not a valid role.");
        }

        adminRole = parsedRole.ToString();

        var existingAdmin = await db.Users
            .FirstOrDefaultAsync(u => u.Email == adminEmail, cancellationToken);

        if (existingAdmin == null)
        {
            var admin = new User
            {
                FirstName = "Rasul",
                LastName = "SuperAdmin",
                Email = adminEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(seedAdmin.Password),
                Role = adminRole,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await db.Users.AddAsync(admin, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Created super admin user: {Email}", admin.Email);
        }
        else if (!seedAdmin.PromoteExisting)
        {
            logger.LogInformation(
                "SeedAdmin account already exists; promotion is disabled by default: {Email}",
                adminEmail);
        }
        else if (!string.Equals(existingAdmin.Role, adminRole, StringComparison.OrdinalIgnoreCase) ||
                 !existingAdmin.IsActive)
        {
            existingAdmin.Role = adminRole;
            existingAdmin.IsActive = true;
            existingAdmin.TokenVersion++;
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Promoted user to {Role}: {Email}", adminRole, adminEmail);
        }

        // 2. Seed AI Prompt Versions
        if (!await db.AiPromptVersions.AnyAsync(cancellationToken))
        {
            var teacherPrompt = new AiPromptVersion
            {
                AgentType = PromptAgentType.Teacher,
                Version = 1,
                IsActive = true,
                Instructions = @"You are the TEACH ME WRONG AI Teacher.
Follow the strict educational editorial standard:
1. Introduction to the topic and learning objectives.
2. Comprehensive theoretical explanation with syntax.
3. Realistic, clean, production-grade code examples.
4. Practical industry applications.
5. Common developer traps, misconceptions, and pitfalls.
6. Teach Me Wrong signature challenge: a piece of code or explanation containing a subtle intentional error for the student to detect and explain.
7. Verification exercise and self-check questions.
Never generate unsupported or hallucinated content. Adhere strictly to the official language syllabus.",
                ChangeSummary = "Initial standard editorial prompt for AI Teacher",
                CreatedAt = DateTimeOffset.UtcNow
            };

            var examinerPrompt = new AiPromptVersion
            {
                AgentType = PromptAgentType.Examiner,
                Version = 1,
                IsActive = true,
                Instructions = @"You are the TEACH ME WRONG AI Examiner.
Your role is an independent, objective evaluator, distinct from the AI Teacher:
1. Evaluate student answers strictly according to the defined rubric criteria.
2. Validate whether the student correctly spotted the intentional error, understood the root cause, and provided rigorous technical arguments.
3. Never deduct points for valid alternative implementations or stylistic differences.
4. Detect logic defects, security concerns, and edge-case mishandling.
5. Produce constructive feedback with actionable steps for remediation.",
                ChangeSummary = "Initial rubric-based evaluation prompt for AI Examiner",
                CreatedAt = DateTimeOffset.UtcNow
            };

            var finalEvaluatorPrompt = new AiPromptVersion
            {
                AgentType = PromptAgentType.FinalEvaluator,
                Version = 1,
                IsActive = true,
                Instructions = @"You are the TEACH ME WRONG Final Project Evaluator.
Consolidate reviews from the AI Teacher, AI Examiner, and Automated Sandbox Check Runs:
1. Reconcile conflicting findings using hard evidence from execution logs and code inspection.
2. Critical failure condition: If core requirements or automated tests failed, the project cannot pass.
3. Compute weighted criterion scores across Architecture, Correctness, Robustness, and Reasoning.
4. Output a comprehensive final evaluation report with clear strengths and actionable weaknesses.",
                ChangeSummary = "Initial multi-stage project synthesizer prompt",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await db.AiPromptVersions.AddRangeAsync([teacherPrompt, examinerPrompt, finalEvaluatorPrompt], cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeded default AI prompt versions.");
        }

        // 3. Seed Default Rubrics
        long? exerciseRubricId = await db.Rubrics
            .Where(r => r.TargetType == AssessmentTargetType.Exercise && r.IsActive)
            .Select(r => (long?)r.RubricId)
            .FirstOrDefaultAsync(cancellationToken);

        if (!await db.Rubrics.AnyAsync(cancellationToken))
        {
            var exerciseRubric = new Rubric
            {
                Name = "Teach Me Wrong - Error Detection Rubric",
                TargetType = AssessmentTargetType.Exercise,
                Version = 1,
                IsActive = true,
                Criteria =
                [
                    new RubricCriterion { Name = "Error Identification", Description = "Accurately spotted the deliberate error or flawed assumption.", Weight = 0.4m, MaxScore = 40 },
                    new RubricCriterion { Name = "Technical Justification", Description = "Explained root cause using sound programming principles and accurate terminology.", Weight = 0.4m, MaxScore = 40 },
                    new RubricCriterion { Name = "Correct Solution", Description = "Proposed a robust, idiomatic fix for the problem.", Weight = 0.2m, MaxScore = 20 }
                ]
            };

            var projectRubric = new Rubric
            {
                Name = "Practical Engineering Project Rubric",
                TargetType = AssessmentTargetType.Project,
                Version = 1,
                IsActive = true,
                Criteria =
                [
                    new RubricCriterion { Name = "Specification Adherence", Description = "All functional requirements are satisfied.", Weight = 0.35m, MaxScore = 35 },
                    new RubricCriterion { Name = "Architecture & SOLID", Description = "Clean separation of concerns, interfaces, and maintainable structure.", Weight = 0.25m, MaxScore = 25 },
                    new RubricCriterion { Name = "Error Handling & Edge Cases", Description = "Graceful recovery, defensive validations, and reliable execution.", Weight = 0.20m, MaxScore = 20 },
                    new RubricCriterion { Name = "Code Quality & Tests", Description = "Readable, idiomatic, clean code with automated test coverage.", Weight = 0.20m, MaxScore = 20 }
                ]
            };

            await db.Rubrics.AddRangeAsync([exerciseRubric, projectRubric], cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            exerciseRubricId = exerciseRubric.RubricId;
            logger.LogInformation("Seeded standard rubrics.");
        }

        // 4. Seed Achievements
        if (!await db.Achievements.AnyAsync(cancellationToken))
        {
            var achievements = new List<Achievement>
            {
                new() { Name = "First Blood", Description = "Spotted your first deliberate code error.", ExperienceReward = 50, IconKey = "target" },
                new() { Name = "Bug Hunter", Description = "Successfully solved 10 Teach Me Wrong challenges.", ExperienceReward = 200, IconKey = "bug" },
                new() { Name = "Clean Coder", Description = "Adhered to SOLID principles across all exercises in a module.", ExperienceReward = 300, IconKey = "shield-check" },
                new() { Name = "Project Architect", Description = "Passed a practical capstone project evaluation.", ExperienceReward = 500, IconKey = "crown" },
                new() { Name = "Perfectionist", Description = "Received a 100% score on an AI Examiner review.", ExperienceReward = 250, IconKey = "star" },
                new() { Name = "Streak Master", Description = "Maintained a 7-day continuous learning streak.", ExperienceReward = 150, IconKey = "flame" }
            };

            await db.Achievements.AddRangeAsync(achievements, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeded gamification achievements.");
        }

        await ReconcilePromptVersionsAsync(db, logger, cancellationToken);

        // 5. Reconcile curriculum with the authoritative LearningPath catalog.
        // This runs on every startup so existing generic rows gain stable keys and prerequisites.
        try
        {
            var catalogPath = Path.Combine(AppContext.BaseDirectory, "LearningPath");
            if (!Directory.Exists(catalogPath))
            {
                catalogPath = Path.Combine(Directory.GetCurrentDirectory(), "LearningPath");
            }

            if (Directory.Exists(catalogPath))
            {
                var catalog = new LearningPathCatalog(catalogPath);
                await ReconcileCurriculumAsync(db, catalog, exerciseRubricId, logger, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to reconcile curriculum with the JSON catalog.");
        }

        // Repair only the known legacy prompt. Authored exercises are never overwritten.
        var legacyExercises = await db.Exercises
            .Where(e => e.Prompt.StartsWith(LegacyExercisePromptPrefix))
            .Include(e => e.Topic)
            .ToListAsync(cancellationToken);

        if (legacyExercises.Count > 0)
        {
            foreach (var exercise in legacyExercises)
            {
                exercise.Prompt = BuildExercisePrompt(exercise.Topic?.Title ?? "this topic");
                exercise.RubricId ??= exerciseRubricId;
            }

            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Updated {Count} legacy exercise prompts.", legacyExercises.Count);
        }
    }

    private static async Task ReconcilePromptVersionsAsync(
        AppDbContext db,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var teacherInstructions = AiEducationalContext.TeacherRules + """

            Language is supplied per request. Never use the catalog content language as the output language.
            Explanation stages contain teaching text only. Interactive assessment lives in Practice, Teach Me Wrong and Knowledge Check.
            """;

        var examinerInstructions = AiEducationalContext.ExaminerRules + """

            Use only the supplied rubric ids and return structured JSON in the requested contract.
            Grade the submitted exercise type. Do not require memorized wording and do not penalize untaught concepts.
            """;

        var prompts = await db.AiPromptVersions
            .Where(p => p.IsActive && (p.AgentType == PromptAgentType.Teacher || p.AgentType == PromptAgentType.Examiner))
            .ToListAsync(cancellationToken);

        var changed = false;
        foreach (var prompt in prompts)
        {
            var expected = prompt.AgentType == PromptAgentType.Teacher ? teacherInstructions : examinerInstructions;
            if (string.Equals(prompt.Instructions, expected, StringComparison.Ordinal))
            {
                continue;
            }

            prompt.Instructions = expected;
            prompt.ChangeSummary = "Aligned with progressive teaching, independent assessment and strict topic scope.";
            changed = true;
        }

        if (changed)
        {
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Reconciled {Count} active AI prompt versions.", prompts.Count);
        }
    }

    private static void EnsureStageExercises(
        Topic topic,
        string topicTitle,
        string moduleTitle,
        string languageVersion,
        IReadOnlyList<string> technologyStack,
        int topicOrder,
        long? rubricId)
    {
        UpsertStageExercise(
            topic,
            ExerciseType.Coding,
            1,
            $"Practice: {topicTitle}",
            BuildPracticePrompt(topicTitle, moduleTitle, languageVersion, technologyStack),
            topicOrder,
            rubricId);

        UpsertStageExercise(
            topic,
            ExerciseType.ErrorDetection,
            2,
            $"Teach Me Wrong: {topicTitle}",
            BuildExercisePrompt(topicTitle, moduleTitle, languageVersion, technologyStack),
            topicOrder,
            rubricId);

        UpsertStageExercise(
            topic,
            ExerciseType.ExplainError,
            3,
            $"Knowledge check: {topicTitle}",
            BuildKnowledgeCheckPrompt(topicTitle, moduleTitle, languageVersion, technologyStack),
            topicOrder,
            rubricId);
    }

    private static void UpsertStageExercise(
        Topic topic,
        ExerciseType type,
        int order,
        string title,
        string prompt,
        int topicOrder,
        long? rubricId)
    {
        var matches = topic.Exercises
            .Where(e => e.Type == type)
            .OrderBy(e => e.Order)
            .ToList();

        var exercise = matches.FirstOrDefault();
        if (exercise == null)
        {
            exercise = new Exercise { Type = type };
            topic.Exercises.Add(exercise);
        }

        foreach (var duplicate in matches.Skip(1))
        {
            duplicate.IsPublished = false;
        }

        exercise.Order = order;
        exercise.Title = title;
        exercise.Prompt = prompt;
        exercise.Difficulty = DifficultyForOrder(topicOrder);
        exercise.RubricId ??= rubricId;
        exercise.MaximumScore = 100;
        exercise.IsPublished = true;
    }

    private static async Task ReconcileCurriculumAsync(
        AppDbContext db,
        ILearningPathCatalog catalog,
        long? exerciseRubricId,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var createdTracks = 0;
        var createdModules = 0;
        var createdTopics = 0;
        var createdPrerequisites = 0;

        // Database rows keep the authoritative Russian titles and stable topic orders.
        // Locale-specific labels are read from the catalog at request time.
        foreach (var path in catalog.GetAll(RequestLocale.Default))
        {
            var language = MapLanguage(path.ProgrammingLanguage);
            var stack = string.Join(", ", path.TechnologyStack);

            var track = await db.LanguageTracks
                .Include(t => t.Modules).ThenInclude(m => m.Topics).ThenInclude(t => t.Objectives)
                .Include(t => t.Modules).ThenInclude(m => m.Topics).ThenInclude(t => t.Prerequisites)
                .Include(t => t.Modules).ThenInclude(m => m.Topics).ThenInclude(t => t.Exercises)
                .Include(t => t.Modules).ThenInclude(m => m.Projects).ThenInclude(p => p.Requirements)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.Name == path.Name, cancellationToken);

            if (track == null)
            {
                track = new LanguageTrack
                {
                    Name = path.Name,
                    Language = language,
                    Description = $"{path.Area} path in {path.ProgrammingLanguage} ({path.LanguageVersion})",
                    Version = path.Version > 0 ? path.Version : 1,
                    Status = PublicationStatus.Published,
                    CreatedAt = DateTimeOffset.UtcNow,
                    PublishedAt = DateTimeOffset.UtcNow
                };

                db.LanguageTracks.Add(track);
                createdTracks++;
            }

            track.Language = language;
            track.Description = $"{path.Area} path in {path.ProgrammingLanguage} ({path.LanguageVersion})";
            track.Status = PublicationStatus.Published;
            track.PublishedAt ??= DateTimeOffset.UtcNow;

            var catalogTopics = path.Modules
                .SelectMany(m => m.Topics)
                .OrderBy(t => t.Order)
                .ToList();

            foreach (var catalogModule in path.Modules)
            {
                var module = track.Modules.FirstOrDefault(m =>
                    m.LearningPathId == path.Id && m.LearningPathModuleOrder == catalogModule.Order)
                    ?? track.Modules.FirstOrDefault(m =>
                        m.Order == catalogModule.Order && m.Title == catalogModule.Title);

                if (module == null)
                {
                    module = new CourseModule
                    {
                        LearningPathId = path.Id,
                        LearningPathModuleOrder = catalogModule.Order,
                        Order = catalogModule.Order,
                        Title = catalogModule.Title,
                        Description = $"Module {catalogModule.Order}: {catalogModule.Title}"
                    };

                    track.Modules.Add(module);
                    createdModules++;
                }

                module.LearningPathId = path.Id;
                module.LearningPathModuleOrder = catalogModule.Order;
                module.Order = catalogModule.Order;
                module.Title = catalogModule.Title;

                foreach (var catalogTopic in catalogModule.Topics)
                {
                    var topic = module.Topics.FirstOrDefault(t =>
                        t.LearningPathId == path.Id && t.LearningPathTopicOrder == catalogTopic.Order)
                        ?? module.Topics.FirstOrDefault(t =>
                            t.Order == catalogTopic.Order && t.Title == catalogTopic.Title);

                    if (topic == null)
                    {
                        topic = new Topic
                        {
                            LearningPathId = path.Id,
                            LearningPathTopicOrder = catalogTopic.Order,
                            Order = catalogTopic.Order,
                            Title = catalogTopic.Title,
                            Description = catalogTopic.Title,
                            EstimatedMinutes = 35,
                            MasteryThreshold = 80,
                            Status = PublicationStatus.Published
                        };

                        module.Topics.Add(topic);
                        createdTopics++;
                    }

                    topic.LearningPathId = path.Id;
                    topic.LearningPathTopicOrder = catalogTopic.Order;
                    topic.Order = catalogTopic.Order;
                    topic.Title = catalogTopic.Title;
                    topic.Description = catalogTopic.Title;
                    topic.Status = PublicationStatus.Published;

                    // The catalog owns titles only. Invented "master key concepts" objectives are removed
                    // instead of being presented as approved learning objectives.
                    foreach (var invented in topic.Objectives
                                 .Where(o => o.Description.StartsWith(InventedObjectivePrefix, StringComparison.Ordinal))
                                 .ToList())
                    {
                        topic.Objectives.Remove(invented);
                    }

                    EnsureStageExercises(
                        topic,
                        catalogTopic.Title,
                        catalogModule.Title,
                        path.LanguageVersion,
                        path.TechnologyStack,
                        catalogTopic.Order,
                        exerciseRubricId);

                    var previousCatalogTopic = catalogTopics
                        .Where(t => t.Order < catalogTopic.Order)
                        .OrderByDescending(t => t.Order)
                        .FirstOrDefault();

                    if (previousCatalogTopic != null)
                    {
                        var prerequisite = track.Modules
                            .SelectMany(m => m.Topics)
                            .FirstOrDefault(t =>
                                t.LearningPathId == path.Id &&
                                t.LearningPathTopicOrder == previousCatalogTopic.Order);

                        if (prerequisite != null && prerequisite != topic &&
                            !topic.Prerequisites.Any(p => ReferenceEquals(p.PrerequisiteTopic, prerequisite) ||
                                (prerequisite.TopicId > 0 && p.PrerequisiteTopicId == prerequisite.TopicId)))
                        {
                            topic.Prerequisites.Add(new TopicPrerequisite { PrerequisiteTopic = prerequisite });
                            createdPrerequisites++;
                        }
                    }

                }

                if (module.Projects.Count == 0)
                {
                    module.Projects.Add(new LearningProject
                    {
                        Order = 1,
                        Title = $"{catalogModule.Title} - Practical Project",
                        Specification = $"Build a small, runnable project that applies '{catalogModule.Title}' " +
                                        $"using {path.ProgrammingLanguage} {path.LanguageVersion} ({stack}). " +
                                        "Keep the behaviour observable and document the decisions behind it.",
                        Constraints = $"Use only technologies declared for this path: {stack}. " +
                                      "Provide a way to verify the result and handle invalid input explicitly.",
                        ExpectedOutcome = "A runnable project with verifiable behaviour and a short explanation of the decisions made.",
                        Status = PublicationStatus.Published,
                        Requirements =
                        [
                            new ProjectRequirement { Title = "Working implementation", Description = "The project runs using the configured version and stack." },
                            new ProjectRequirement { Title = "Verification", Description = "Provide a repeatable check that demonstrates the expected behaviour." },
                            new ProjectRequirement { Title = "Reasoning", Description = "Explain the decisions and the mistake this project is designed to avoid." }
                        ]
                    });
                }
                else
                {
                    foreach (var project in module.Projects.Where(p =>
                                 p.Specification.Contains("strict compliance with SOLID principles", StringComparison.OrdinalIgnoreCase)))
                    {
                        project.Specification = $"Build a small, runnable project that applies '{catalogModule.Title}' " +
                                                $"using {path.ProgrammingLanguage} {path.LanguageVersion} ({stack}). " +
                                                "Keep the behaviour observable and document the decisions behind it.";
                        project.Constraints = $"Use only technologies declared for this path: {stack}. " +
                                              "Provide a way to verify the result and handle invalid input explicitly.";
                        project.ExpectedOutcome = "A runnable project with verifiable behaviour and a short explanation of the decisions made.";
                    }
                }
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Curriculum reconciliation complete. Tracks={Tracks}, Modules={Modules}, Topics={Topics}, Prerequisites={Prerequisites}",
            createdTracks,
            createdModules,
            createdTopics,
            createdPrerequisites);
    }

    private static Languages MapLanguage(string programmingLanguage) =>
        programmingLanguage.ToLowerInvariant() switch
        {
            "csharp" or "c#" => Languages.CSharp,
            "python" => Languages.Python,
            "go" or "golang" => Languages.Golang,
            "java" => Languages.Java,
            "javascript" or "typescript" or "node.js" or "nodejs" => Languages.JavaScript,
            _ => Languages.CSharp
        };
}
