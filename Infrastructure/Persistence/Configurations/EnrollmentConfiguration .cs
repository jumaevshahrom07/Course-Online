using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EnrolledAt)
            .HasDefaultValueSql("now()");

        builder.Property(e => e.Status)
            .HasDefaultValue(EnrollmentStatus.Active)
            .HasSentinel(EnrollmentStatus.Active)
            .IsRequired();

        builder.Property(e => e.ProgressPercent)
            .HasDefaultValue(0);

        builder.HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Student)
            .WithMany()
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.StudentId, e.CourseId })
            .IsUnique();
    }
}