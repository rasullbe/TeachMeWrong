using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.FluentApies;

public class GlobalAiUsageConfiguration : IEntityTypeConfiguration<GlobalAiUsage>
{
    public void Configure(EntityTypeBuilder<GlobalAiUsage> builder)
    {
        builder.HasKey(x => x.GlobalAiUsageId);

        builder.Property(x => x.Provider)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Window)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasIndex(x => new { x.Provider, x.Window, x.WindowStartUtc })
            .IsUnique();
    }
}
