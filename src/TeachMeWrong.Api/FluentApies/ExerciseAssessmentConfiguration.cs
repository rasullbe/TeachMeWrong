using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class ExerciseAssessmentConfiguration : IEntityTypeConfiguration<ExerciseAssessment>
{
    public void Configure(EntityTypeBuilder<ExerciseAssessment> builder)
    {
        builder.HasKey(a => a.ExerciseAssessmentId);
        builder.Property(a => a.Feedback).IsRequired();

        builder.HasOne(a => a.ExaminerPromptVersion)
            .WithMany()
            .HasForeignKey(a => a.ExaminerPromptVersionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(a => a.CriterionResults)
            .WithOne(c => c.ExerciseAssessment)
            .HasForeignKey(c => c.ExerciseAssessmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Findings)
            .WithOne(f => f.ExerciseAssessment)
            .HasForeignKey(f => f.ExerciseAssessmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
