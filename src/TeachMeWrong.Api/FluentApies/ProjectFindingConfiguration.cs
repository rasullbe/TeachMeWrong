using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class ProjectFindingConfiguration : IEntityTypeConfiguration<ProjectFinding>
{
    public void Configure(EntityTypeBuilder<ProjectFinding> builder)
    {
        builder.HasKey(f => f.ProjectFindingId);
        builder.Property(f => f.Severity).HasConversion<string>().HasMaxLength(50);
        builder.Property(f => f.Title).IsRequired().HasMaxLength(500);
        builder.Property(f => f.Description).HasMaxLength(4000);
    }
}
