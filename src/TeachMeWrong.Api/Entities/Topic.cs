using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class Topic
{
    public long TopicId { get; set; }
    public long CourseModuleId { get; set; }
    public int Order { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100)]
    public decimal MasteryThreshold { get; set; } = 80;

    [Range(0, int.MaxValue)]
    public int EstimatedMinutes { get; set; }

    /// <summary>Stable key from the authoritative JSON learning path.</summary>
    public string? LearningPathId { get; set; }

    /// <summary>Global topic order in the authoritative JSON learning path.</summary>
    public int? LearningPathTopicOrder { get; set; }

    public PublicationStatus Status { get; set; } = PublicationStatus.Draft;
    public CourseModule? CourseModule { get; set; }
    public ICollection<TopicObjective> Objectives { get; set; } = new List<TopicObjective>();
    public ICollection<TopicPrerequisite> Prerequisites { get; set; } = new List<TopicPrerequisite>();
    public ICollection<TopicPrerequisite> RequiredByTopics { get; set; } = new List<TopicPrerequisite>();
    public ICollection<LessonMaterial> Materials { get; set; } = new List<LessonMaterial>();
    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    public ICollection<TopicProgress> UserProgress { get; set; } = new List<TopicProgress>();
}
