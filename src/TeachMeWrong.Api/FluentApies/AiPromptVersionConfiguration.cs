using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class AiPromptVersionConfiguration : IEntityTypeConfiguration<AiPromptVersion>
{
    public void Configure(EntityTypeBuilder<AiPromptVersion> builder)
    {
        builder.HasKey(p => p.AiPromptVersionId);
        builder.Property(p => p.AgentType).HasConversion<string>().HasMaxLength(50);
        builder.Property(p => p.Instructions).IsRequired();
        builder.Property(p => p.ChangeSummary).HasMaxLength(1000);

        builder.HasOne(p => p.CreatedByUser)
            .WithMany()
            .HasForeignKey(p => p.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
