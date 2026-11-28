using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class AssessmentCriterionResultConfiguration : IEntityTypeConfiguration<AssessmentCriterionResult>
{
    public void Configure(EntityTypeBuilder<AssessmentCriterionResult> builder)
    {
        builder.HasKey(c => c.AssessmentCriterionResultId);
        builder.Property(c => c.Feedback).HasMaxLength(2000);

        builder.HasOne(c => c.RubricCriterion)
            .WithMany()
            .HasForeignKey(c => c.RubricCriterionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
