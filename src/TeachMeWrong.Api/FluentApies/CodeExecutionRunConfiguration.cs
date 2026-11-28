using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.FluentApies;

public class CodeExecutionRunConfiguration : IEntityTypeConfiguration<CodeExecutionRun>
{
    public void Configure(EntityTypeBuilder<CodeExecutionRun> builder)
    {
        builder.HasKey(run => run.CodeExecutionRunId);
        builder.Property(run => run.Language).IsRequired().HasMaxLength(40);
        builder.Property(run => run.Code).IsRequired();
        builder.Property(run => run.Stdin).HasMaxLength(16_384);
        builder.Property(run => run.Status).IsRequired().HasMaxLength(50);
        builder.Property(run => run.Runner).HasMaxLength(50);
        builder.Property(run => run.Stdout).HasMaxLength(131_072);
        builder.Property(run => run.Stderr).HasMaxLength(131_072);
        builder.Property(run => run.Details).HasMaxLength(4_096);

        builder.HasOne(run => run.User)
            .WithMany()
            .HasForeignKey(run => run.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(run => new { run.UserId, run.RequestedAt });
    }
}
