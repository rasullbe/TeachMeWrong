using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class FinalProjectEvaluationConfiguration : IEntityTypeConfiguration<FinalProjectEvaluation>
{
    public void Configure(EntityTypeBuilder<FinalProjectEvaluation> builder)
    {
        builder.HasKey(e => e.FinalProjectEvaluationId);
        builder.Property(e => e.Summary).IsRequired();

        builder.HasOne(e => e.FinalEvaluatorPromptVersion)
            .WithMany()
            .HasForeignKey(e => e.FinalEvaluatorPromptVersionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.CriterionResults)
            .WithOne(c => c.FinalProjectEvaluation)
            .HasForeignKey(c => c.FinalProjectEvaluationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
