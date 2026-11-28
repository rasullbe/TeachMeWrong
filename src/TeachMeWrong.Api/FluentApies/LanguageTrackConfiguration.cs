using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class LanguageTrackConfiguration : IEntityTypeConfiguration<LanguageTrack>
{
    public void Configure(EntityTypeBuilder<LanguageTrack> builder)
    {
        builder.HasKey(t => t.LanguageTrackId);
        builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.Property(t => t.Language).HasConversion<string>().HasMaxLength(50);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(50);

        builder.HasMany(t => t.Modules)
            .WithOne(m => m.LanguageTrack)
            .HasForeignKey(m => m.LanguageTrackId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
