using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Status)
            .HasDefaultValue(AttendanceStatus.Absent)
            .HasSentinel(AttendanceStatus.Absent)
            .IsRequired();

        builder.Property(a => a.SessionDate)
            .HasColumnType("date");

        builder.Property(a => a.MarkedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(a => a.Lesson)
            .WithMany()
            .HasForeignKey(a => a.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Course)
            .WithMany()
            .HasForeignKey(a => a.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Student)
            .WithMany()
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.MarkedByInstructor)
            .WithMany()
            .HasForeignKey(a => a.MarkedByInstructorId)
            .OnDelete(DeleteBehavior.Restrict);

        // One attendance record per student per lesson/session — marking again
        // updates it (see repository Upsert), it never duplicates.
        builder.HasIndex(a => new { a.StudentId, a.LessonId })
            .IsUnique();

        // Speeds up "all attendance for this course" / "all for this lesson" reports.
        builder.HasIndex(a => a.CourseId);
        builder.HasIndex(a => a.LessonId);
    }
}
