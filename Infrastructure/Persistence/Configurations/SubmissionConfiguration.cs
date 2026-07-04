using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class SubmissionConfiguration : IEntityTypeConfiguration<Submission>
{
    public void Configure(EntityTypeBuilder<Submission> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Status)
            .HasDefaultValue(SubmissionStatus.NotStarted)
            .HasSentinel(SubmissionStatus.NotStarted)
            .IsRequired();

        builder.HasOne(s => s.Assignment)
            .WithMany(a => a.Submissions)
            .HasForeignKey(s => s.AssignmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Student)
            .WithMany()
            .HasForeignKey(s => s.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // One submission per (Assignment, Student) — same upsert pattern as
        // Attendance: creating again just updates the existing row.
        builder.HasIndex(s => new { s.AssignmentId, s.StudentId })
            .IsUnique();

        // Speeds up "all submissions for this assignment" (heatmap row build)
        // and "all submissions across courses for this student" (student's own
        // assignment list).
        builder.HasIndex(s => s.StudentId);
    }
}
