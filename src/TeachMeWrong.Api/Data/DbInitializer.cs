using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.LearningPath;

namespace TeachMeWrong.Api.Data;

public static class DbInitializer
{
    private const string LegacyExercisePromptPrefix = "Analyze the provided explanation and code for ";

    private static string BuildExercisePrompt(string topicTitle) =>
        $"Using the lesson material and objectives for {topicTitle}, identify one concrete incorrect claim or common misconception. " +
        "State the mistaken claim, explain why it is wrong, give a corrected version, and name the principle that confirms the correction. " +
        "Answer format: 1. Mistake. 2. Correction. 3. Why it matters.";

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

        // 5. Seed Language Tracks from LearningPath catalog if empty
        if (!await db.LanguageTracks.AnyAsync(cancellationToken))
        {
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
                    var paths = catalog.GetAll();

                    foreach (var path in paths)
                    {
                        var language = path.ProgrammingLanguage.ToLower() switch
                        {
                            "csharp" or "c#" => Languages.CSharp,
                            "python" => Languages.Python,
                            "go" => Languages.Golang,
                            "java" => Languages.Java,
                            "javascript" or "typescript" => Languages.JavaScript,
                            _ => Languages.CSharp
                        };

                        var track = new LanguageTrack
                        {
                            Name = path.Name,
                            Language = language,
                            Description = $"{path.Area} path in {path.ProgrammingLanguage} ({path.LanguageVersion})",
                            Version = path.Version > 0 ? path.Version : 1,
                            Status = PublicationStatus.Published,
                            CreatedAt = DateTimeOffset.UtcNow,
                            PublishedAt = DateTimeOffset.UtcNow
                        };

                        foreach (var m in path.Modules)
                        {
                            var module = new CourseModule
                            {
                                Order = m.Order,
                                Title = m.Title,
                                Description = $"Module {m.Order}: {m.Title}"
                            };

                            foreach (var t in m.Topics)
                            {
                                var topic = new Topic
                                {
                                    Order = t.Order,
                                    Title = t.Title,
                                    Description = $"Topic {t.Order}: {t.Title}",
                                    EstimatedMinutes = 45,
                                    MasteryThreshold = 80,
                                    Status = PublicationStatus.Published
                                };

                                topic.Objectives.Add(new TopicObjective
                                {
                                    Description = $"Master key concepts and avoid pitfalls in {t.Title}"
                                });

                                // Add a default Teach Me Wrong exercise. The prompt asks for a real mistake,
                                // correction, and principle without inventing a flawed snippet that does not exist.
                                topic.Exercises.Add(new Exercise
                                {
                                    Order = 1,
                                    Title = $"Detect Flaw in {t.Title}",
                                    Prompt = BuildExercisePrompt(t.Title),
                                    RubricId = exerciseRubricId,
                                    Type = ExerciseType.ErrorDetection,
                                    Difficulty = 1,
                                    MaximumScore = 100,
                                    IsPublished = true
                                });

                                module.Topics.Add(topic);
                            }

                            // Add a practical capstone project per module
                            module.Projects.Add(new LearningProject
                            {
                                Order = 1,
                                Title = $"{m.Title} - Practical Project",
                                Specification = $"Implement an end-to-end module solution applying {m.Title} concepts. Ensure strict compliance with SOLID principles, error handling, and modular structure.",
                                Constraints = "Must compile cleanly, pass all automated tests, and separate concerns into clear layers/interfaces.",
                                ExpectedOutcome = "Fully working module with passing automated checks and documentation.",
                                Status = PublicationStatus.Published,
                                Requirements =
                                [
                                    new ProjectRequirement { Title = "Interfaces & Decoupling", Description = "All business services must have explicit interfaces." },
                                    new ProjectRequirement { Title = "Automated Tests", Description = "Provide unit tests verifying core logic." }
                                ]
                            });

                            track.Modules.Add(module);
                        }

                        await db.LanguageTracks.AddAsync(track, cancellationToken);
                    }

                    await db.SaveChangesAsync(cancellationToken);
                    logger.LogInformation("Seeded curriculum tracks from LearningPath JSON files.");
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to auto-seed tracks from JSON catalog.");
            }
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
}
