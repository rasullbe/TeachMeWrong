using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class TopicProgressConfiguration : IEntityTypeConfiguration<TopicProgress>
{
    public void Configure(EntityTypeBuilder<TopicProgress> builder)
    {
        builder.HasKey(p => p.TopicProgressId);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(50);
        builder.HasIndex(p => new { p.UserId, p.TopicId }).IsUnique();

        builder.HasOne(p => p.User)
            .WithMany(u => u.TopicProgress)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
