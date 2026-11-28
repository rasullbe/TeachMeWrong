using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.FluentApies;

public class ExperienceAwardConfiguration : IEntityTypeConfiguration<ExperienceAward>
{
    public void Configure(EntityTypeBuilder<ExperienceAward> builder)
    {
        builder.HasKey(award => award.ExperienceAwardId);
        builder.Property(award => award.SourceType).HasConversion<string>().HasMaxLength(50);
        builder.Property(award => award.Reason).IsRequired().HasMaxLength(500);

        builder.HasOne(award => award.User)
            .WithMany()
            .HasForeignKey(award => award.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(award => new { award.UserId, award.SourceType, award.SourceId })
            .IsUnique();
    }
}
