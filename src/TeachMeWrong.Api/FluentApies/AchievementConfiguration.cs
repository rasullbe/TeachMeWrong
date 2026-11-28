using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
{
    public void Configure(EntityTypeBuilder<Achievement> builder)
    {
        builder.HasKey(a => a.AchievementId);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Description).IsRequired().HasMaxLength(2000);
        builder.Property(a => a.IconKey).HasMaxLength(100);

        builder.HasMany(a => a.Users)
            .WithOne(u => u.Achievement)
            .HasForeignKey(u => u.AchievementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
