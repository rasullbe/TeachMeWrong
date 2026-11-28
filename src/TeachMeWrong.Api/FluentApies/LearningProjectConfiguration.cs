using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class LearningProjectConfiguration : IEntityTypeConfiguration<LearningProject>
{
    public void Configure(EntityTypeBuilder<LearningProject> builder)
    {
        builder.HasKey(p => p.LearningProjectId);
        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Specification).IsRequired();
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(50);

        builder.HasOne(p => p.Rubric)
            .WithMany(r => r.Projects)
            .HasForeignKey(p => p.RubricId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(p => p.Requirements)
            .WithOne(r => r.LearningProject)
            .HasForeignKey(r => r.LearningProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Submissions)
            .WithOne(s => s.LearningProject)
            .HasForeignKey(s => s.LearningProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
