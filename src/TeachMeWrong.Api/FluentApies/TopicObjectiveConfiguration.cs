using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class TopicObjectiveConfiguration : IEntityTypeConfiguration<TopicObjective>
{
    public void Configure(EntityTypeBuilder<TopicObjective> builder)
    {
        builder.HasKey(o => o.TopicObjectiveId);
        builder.Property(o => o.Description).IsRequired().HasMaxLength(1000);
    }
}
