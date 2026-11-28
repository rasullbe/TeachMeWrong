using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class ProjectReviewConfiguration : IEntityTypeConfiguration<ProjectReview>
{
    public void Configure(EntityTypeBuilder<ProjectReview> builder)
    {
        builder.HasKey(r => r.ProjectReviewId);
        builder.Property(r => r.Reviewer).HasConversion<string>().HasMaxLength(50);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(r => r.Summary).IsRequired();

        builder.HasOne(r => r.PromptVersion)
            .WithMany()
            .HasForeignKey(r => r.PromptVersionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(r => r.Findings)
            .WithOne(f => f.ProjectReview)
            .HasForeignKey(f => f.ProjectReviewId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
