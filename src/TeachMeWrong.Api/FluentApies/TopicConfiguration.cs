using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder.HasKey(t => t.TopicId);
        builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Description).IsRequired().HasMaxLength(4000);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(t => t.LearningPathId).HasMaxLength(100);
        builder.HasIndex(t => new { t.LearningPathId, t.LearningPathTopicOrder });

        builder.HasMany(t => t.Objectives)
            .WithOne(o => o.Topic)
            .HasForeignKey(o => o.TopicId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Prerequisites)
            .WithOne(p => p.Topic)
            .HasForeignKey(p => p.TopicId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.RequiredByTopics)
            .WithOne(p => p.PrerequisiteTopic)
            .HasForeignKey(p => p.PrerequisiteTopicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.Materials)
            .WithOne(m => m.Topic)
            .HasForeignKey(m => m.TopicId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Exercises)
            .WithOne(e => e.Topic)
            .HasForeignKey(e => e.TopicId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.UserProgress)
            .WithOne(p => p.Topic)
            .HasForeignKey(p => p.TopicId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
