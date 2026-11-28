using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class AutomatedCheckRunConfiguration : IEntityTypeConfiguration<AutomatedCheckRun>
{
    public void Configure(EntityTypeBuilder<AutomatedCheckRun> builder)
    {
        builder.HasKey(r => r.AutomatedCheckRunId);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(50);

        builder.HasOne<CodeExecutionRun>()
            .WithMany()
            .HasForeignKey(r => r.CodeExecutionRunId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(r => r.Results)
            .WithOne(res => res.AutomatedCheckRun)
            .HasForeignKey(res => res.AutomatedCheckRunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
