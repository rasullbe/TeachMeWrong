using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class RubricConfiguration : IEntityTypeConfiguration<Rubric>
{
    public void Configure(EntityTypeBuilder<Rubric> builder)
    {
        builder.HasKey(r => r.RubricId);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
        builder.Property(r => r.TargetType).HasConversion<string>().HasMaxLength(50);

        builder.HasMany(r => r.Criteria)
            .WithOne(c => c.Rubric)
            .HasForeignKey(c => c.RubricId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
