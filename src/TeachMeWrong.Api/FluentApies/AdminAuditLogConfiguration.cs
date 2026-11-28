using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class AdminAuditLogConfiguration : IEntityTypeConfiguration<AdminAuditLog>
{
    public void Configure(EntityTypeBuilder<AdminAuditLog> builder)
    {
        builder.HasKey(l => l.AdminAuditLogId);
        builder.Property(l => l.Action).IsRequired().HasMaxLength(200);
        builder.Property(l => l.EntityType).IsRequired().HasMaxLength(200);
        builder.Property(l => l.EntityId).HasMaxLength(100);
        builder.Property(l => l.ChangeSummary).HasMaxLength(4000);

        builder.HasOne(l => l.User)
            .WithMany()
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
