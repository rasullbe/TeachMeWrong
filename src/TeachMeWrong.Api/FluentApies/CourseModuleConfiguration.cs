using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class CourseModuleConfiguration : IEntityTypeConfiguration<CourseModule>
{
    public void Configure(EntityTypeBuilder<CourseModule> builder)
    {
        builder.HasKey(m => m.CourseModuleId);
        builder.Property(m => m.Title).IsRequired().HasMaxLength(200);
        builder.Property(m => m.Description).HasMaxLength(2000);
        builder.Property(m => m.LearningPathId).HasMaxLength(100);
        builder.HasIndex(m => new { m.LearningPathId, m.LearningPathModuleOrder });

        builder.HasMany(m => m.Topics)
            .WithOne(t => t.CourseModule)
            .HasForeignKey(t => t.CourseModuleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Projects)
            .WithOne(p => p.CourseModule)
            .HasForeignKey(p => p.CourseModuleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
