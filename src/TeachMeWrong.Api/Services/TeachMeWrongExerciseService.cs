using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.LearningPath;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class TeachMeWrongExerciseService : ITeachMeWrongExerciseService
{
    private readonly IExerciseRepository _exerciseRepository;
    private readonly ICurriculumRepository _curriculumRepository;
    private readonly ILearningPathCatalog _catalog;
    private readonly IAiExaminerService _aiExaminerService;
    private readonly IAiUsageLimiter _aiUsageLimiter;
    private readonly ICurriculumService _curriculumService;
    private readonly IUnitOfWork _unitOfWork;

    public TeachMeWrongExerciseService(
        IExerciseRepository exerciseRepository,
        ICurriculumRepository curriculumRepository,
        ILearningPathCatalog catalog,
        IAiExaminerService aiExaminerService,
        IAiUsageLimiter aiUsageLimiter,
        ICurriculumService curriculumService,
        IUnitOfWork unitOfWork)
    {
        _exerciseRepository = exerciseRepository;
        _curriculumRepository = curriculumRepository;
        _catalog = catalog;
        _aiExaminerService = aiExaminerService;
        _aiUsageLimiter = aiUsageLimiter;
        _curriculumService = curriculumService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<Exercise>> GetExercisesByTopicAsync(
        long topicId,
        string locale,
        CancellationToken cancellationToken = default)
    {
        var exercises = await _exerciseRepository.GetExercisesByTopicAsync(topicId, cancellationToken);
        var topic = await _curriculumRepository.GetTopicByIdAsync(topicId, cancellationToken);
        return exercises
            .Select(exercise => ExerciseLocalization.Localize(exercise, topic, _catalog, locale))
            .ToList();
    }

    public async Task<Exercise> GetExerciseByIdAsync(
        long exerciseId,
        string locale,
        CancellationToken cancellationToken = default)
    {
        var exercise = await _exerciseRepository.GetExerciseWithRubricAsync(exerciseId, cancellationToken);
        if (exercise == null)
        {
            throw new NotFoundException("Exercise", exerciseId);
        }
        return ExerciseLocalization.Localize(exercise, exercise.Topic, _catalog, locale);
    }

    public async Task<ExerciseAttempt> SubmitAttemptAsync(
        long exerciseId,
        long userId,
        string response,
        string locale,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(response))
        {
            throw new ValidationException("Attempt response cannot be empty.");
        }

        var exercise = await GetExerciseByIdAsync(exerciseId, locale, cancellationToken);

        // Verify topic access
        var canAccess = await _curriculumService.CanAccessTopicAsync(userId, exercise.TopicId, cancellationToken);
        if (!canAccess)
        {
            throw new ForbiddenException("Prerequisite topics must be completed before attempting this exercise.");
        }

        var attempt = new ExerciseAttempt
        {
            ExerciseId = exerciseId,
            UserId = userId,
            Response = response.Trim(),
            Status = ExerciseAttemptStatus.Submitted,
            StartedAt = DateTimeOffset.UtcNow,
            SubmittedAt = DateTimeOffset.UtcNow
        };

        // Reserve quota before persisting the attempt so a rejected request leaves no orphan submission.
        var reservation = await _aiUsageLimiter.ReserveAsync(
            userId,
            AiUsageOperation.Assessment,
            cancellationToken);

        var savedAttempt = await _exerciseRepository.SaveAttemptAsync(attempt, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Run AI Examiner evaluation
        await _aiExaminerService.EvaluateAttemptAsync(
            savedAttempt.ExerciseAttemptId,
            reservation,
            locale,
            cancellationToken);

        // Reload full attempt with assessments
        var evaluatedAttempt = await _exerciseRepository.GetAttemptWithAssessmentsAsync(savedAttempt.ExerciseAttemptId, cancellationToken);
        return evaluatedAttempt ?? savedAttempt;
    }

    public async Task<IReadOnlyList<ExerciseAttempt>> GetUserAttemptsAsync(long userId, long exerciseId, CancellationToken cancellationToken = default) =>
        await _exerciseRepository.GetUserAttemptsByExerciseAsync(userId, exerciseId, cancellationToken);
}
