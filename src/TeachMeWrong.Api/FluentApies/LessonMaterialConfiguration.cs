using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.FluentApies;

public class LessonMaterialConfiguration : IEntityTypeConfiguration<LessonMaterial>
{
    public void Configure(EntityTypeBuilder<LessonMaterial> builder)
    {
        builder.HasKey(m => m.LessonMaterialId);
        builder.Property(m => m.Title).IsRequired().HasMaxLength(200);
        builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(50);

        builder.HasOne(m => m.TeacherPromptVersion)
            .WithMany()
            .HasForeignKey(m => m.TeacherPromptVersionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
