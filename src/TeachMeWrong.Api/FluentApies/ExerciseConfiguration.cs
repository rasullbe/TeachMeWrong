using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.HasKey(e => e.ExerciseId);
        builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Prompt).IsRequired();
        builder.Property(e => e.Type).HasConversion<string>().HasMaxLength(50);

        builder.HasOne(e => e.Rubric)
            .WithMany(r => r.Exercises)
            .HasForeignKey(e => e.RubricId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.Attempts)
            .WithOne(a => a.Exercise)
            .HasForeignKey(a => a.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
