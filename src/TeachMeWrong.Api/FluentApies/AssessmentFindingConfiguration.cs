using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class AssessmentFindingConfiguration : IEntityTypeConfiguration<AssessmentFinding>
{
    public void Configure(EntityTypeBuilder<AssessmentFinding> builder)
    {
        builder.HasKey(f => f.AssessmentFindingId);
        builder.Property(f => f.Severity).HasConversion<string>().HasMaxLength(50);
        builder.Property(f => f.Description).IsRequired().HasMaxLength(500);
        builder.Property(f => f.Evidence).HasMaxLength(4000);
    }
}
