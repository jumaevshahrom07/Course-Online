using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Status)
            .HasDefaultValue(AssignmentStatus.Draft)
            .HasSentinel(AssignmentStatus.Draft)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(a => a.Course)
            .WithMany()
            .HasForeignKey(a => a.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Optional link to a specific lesson — if the lesson is deleted, keep
        // the assignment (SetNull) rather than cascading, since the assignment
        // may still be referenced by graded submissions/history.
        builder.HasOne(a => a.Lesson)
            .WithMany()
            .HasForeignKey(a => a.LessonId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(a => a.CreatedByInstructor)
            .WithMany()
            .HasForeignKey(a => a.CreatedByInstructorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Speeds up "all assignments for this course" (the most common query —
        // course page, heatmap) and "assignments due soon" style lookups.
        builder.HasIndex(a => a.CourseId);
        builder.HasIndex(a => a.DueDate);
    }
}
