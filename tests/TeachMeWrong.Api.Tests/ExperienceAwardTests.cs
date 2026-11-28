using Microsoft.Extensions.Logging.Abstractions;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class ExperienceAwardTests
{
    [Fact]
    public async Task SameSource_AwardsExperienceOnlyOnce()
    {
        var user = new User { UserId = 1, Email = "student@example.test", FirstName = "Test", LastName = "User" };
        var users = new FakeUserRepository(user);
        var gamification = new FakeGamificationRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new GamificationService(
            gamification,
            users,
            unitOfWork,
            NullLogger<GamificationService>.Instance);

        await service.AwardExperienceAsync(
            user.UserId,
            50,
            ExperienceAwardSource.ExerciseAssessment,
            77,
            "Passed exercise assessment");
        await service.AwardExperienceAsync(
            user.UserId,
            50,
            ExperienceAwardSource.ExerciseAssessment,
            77,
            "Passed exercise assessment");

        Assert.Equal(50, user.ExperiencePoints);
        Assert.Single(gamification.Awards);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DifferentSource_StillAwardsExperience()
    {
        var user = new User { UserId = 2, Email = "student2@example.test", FirstName = "Test", LastName = "User" };
        var service = new GamificationService(
            new FakeGamificationRepository(),
            new FakeUserRepository(user),
            new FakeUnitOfWork(),
            NullLogger<GamificationService>.Instance);

        await service.AwardExperienceAsync(user.UserId, 50, ExperienceAwardSource.ExerciseAssessment, 1, "Exercise");
        await service.AwardExperienceAsync(user.UserId, 250, ExperienceAwardSource.ProjectEvaluation, 1, "Project");

        Assert.Equal(300, user.ExperiencePoints);
    }
}
