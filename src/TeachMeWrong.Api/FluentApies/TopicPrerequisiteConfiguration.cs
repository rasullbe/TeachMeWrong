using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class TopicPrerequisiteConfiguration : IEntityTypeConfiguration<TopicPrerequisite>
{
    public void Configure(EntityTypeBuilder<TopicPrerequisite> builder)
    {
        builder.HasKey(p => p.TopicPrerequisiteId);
        builder.HasIndex(p => new { p.TopicId, p.PrerequisiteTopicId }).IsUnique();
    }
}
