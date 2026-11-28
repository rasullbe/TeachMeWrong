using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class FinalCriterionResultConfiguration : IEntityTypeConfiguration<FinalCriterionResult>
{
    public void Configure(EntityTypeBuilder<FinalCriterionResult> builder)
    {
        builder.HasKey(c => c.FinalCriterionResultId);
        builder.Property(c => c.Feedback).HasMaxLength(2000);

        builder.HasOne(c => c.RubricCriterion)
            .WithMany()
            .HasForeignKey(c => c.RubricCriterionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
