using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class ExerciseAttemptConfiguration : IEntityTypeConfiguration<ExerciseAttempt>
{
    public void Configure(EntityTypeBuilder<ExerciseAttempt> builder)
    {
        builder.HasKey(a => a.ExerciseAttemptId);
        builder.Property(a => a.Response).IsRequired();
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(50);

        builder.HasOne(a => a.User)
            .WithMany(u => u.ExerciseAttempts)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Assessments)
            .WithOne(asmt => asmt.ExerciseAttempt)
            .HasForeignKey(asmt => asmt.ExerciseAttemptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
