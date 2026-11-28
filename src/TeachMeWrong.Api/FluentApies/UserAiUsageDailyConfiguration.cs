using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.FluentApies;

public class UserAiUsageDailyConfiguration : IEntityTypeConfiguration<UserAiUsageDaily>
{
    public void Configure(EntityTypeBuilder<UserAiUsageDaily> builder)
    {
        builder.HasKey(x => x.UserAiUsageDailyId);

        builder.Property(x => x.OperationType)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasIndex(x => new { x.UserId, x.UtcDate, x.OperationType })
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
