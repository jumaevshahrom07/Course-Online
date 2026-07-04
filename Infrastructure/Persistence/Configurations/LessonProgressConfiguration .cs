using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class LessonProgressConfiguration : IEntityTypeConfiguration<LessonProgress>
{
    public void Configure(EntityTypeBuilder<LessonProgress> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.WatchedSeconds)
            .HasDefaultValue(0);

        builder.Property(p => p.IsCompleted)
            .HasDefaultValue(false);

        builder.Property(p => p.UpdatedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(p => p.Lesson)
            .WithMany(l => l.ProgressRecords)
            .HasForeignKey(p => p.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Student)
            .WithMany()
            .HasForeignKey(p => p.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // One progress row per student per lesson.
        builder.HasIndex(p => new { p.StudentId, p.LessonId })
            .IsUnique();
    }
}
