using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class AutomatedCheckResultConfiguration : IEntityTypeConfiguration<AutomatedCheckResult>
{
    public void Configure(EntityTypeBuilder<AutomatedCheckResult> builder)
    {
        builder.HasKey(r => r.AutomatedCheckResultId);
        builder.Property(r => r.CheckName).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Details).HasMaxLength(2000);
        builder.Property(r => r.DurationMs);
    }
}
