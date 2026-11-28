using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class AiOperationLogConfiguration : IEntityTypeConfiguration<AiOperationLog>
{
    public void Configure(EntityTypeBuilder<AiOperationLog> builder)
    {
        builder.HasKey(l => l.AiOperationLogId);
        builder.Property(l => l.AgentType).HasConversion<string>().HasMaxLength(50);
        builder.Property(l => l.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(l => l.Model).HasMaxLength(100);
        builder.Property(l => l.CorrelationId).HasMaxLength(100);

        builder.HasOne(l => l.User)
            .WithMany()
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(l => l.PromptVersion)
            .WithMany()
            .HasForeignKey(l => l.PromptVersionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
