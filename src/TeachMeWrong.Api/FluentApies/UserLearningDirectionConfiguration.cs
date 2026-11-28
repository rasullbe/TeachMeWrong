using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.FluentApies;

public class UserLearningDirectionConfiguration : IEntityTypeConfiguration<UserLearningDirection>
{
    public void Configure(EntityTypeBuilder<UserLearningDirection> builder)
    {
        builder.HasKey(direction => direction.UserLearningDirectionId);
        builder.Property(direction => direction.Direction).IsRequired().HasMaxLength(100);

        builder.HasOne(direction => direction.User)
            .WithMany(user => user.LearningDirections)
            .HasForeignKey(direction => direction.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(direction => new { direction.UserId, direction.Direction }).IsUnique();
    }
}
