using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class ProjectSubmissionConfiguration : IEntityTypeConfiguration<ProjectSubmission>
{
    public void Configure(EntityTypeBuilder<ProjectSubmission> builder)
    {
        builder.HasKey(s => s.ProjectSubmissionId);
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(s => s.RepositoryUrl).HasMaxLength(500);
        builder.Property(s => s.Language).HasMaxLength(40);
        builder.Property(s => s.SourceCode).HasMaxLength(200_000);
        builder.Property(s => s.TestStdin).HasMaxLength(16_384);
        builder.Property(s => s.ExpectedStdout).HasMaxLength(16_384);

        builder.HasOne(s => s.User)
            .WithMany(u => u.ProjectSubmissions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Reviews)
            .WithOne(r => r.ProjectSubmission)
            .HasForeignKey(r => r.ProjectSubmissionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.AutomatedCheckRuns)
            .WithOne(r => r.ProjectSubmission)
            .HasForeignKey(r => r.ProjectSubmissionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.FinalEvaluations)
            .WithOne(e => e.ProjectSubmission)
            .HasForeignKey(e => e.ProjectSubmissionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
