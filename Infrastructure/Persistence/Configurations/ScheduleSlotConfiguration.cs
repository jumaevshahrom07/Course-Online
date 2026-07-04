using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ScheduleSlotConfiguration : IEntityTypeConfiguration<ScheduleSlot>
{
    public void Configure(EntityTypeBuilder<ScheduleSlot> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.DayOfWeek)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(s => s.StartTime)
            .HasColumnType("time");

        builder.Property(s => s.EndTime)
            .HasColumnType("time");

        builder.Property(s => s.EffectiveFrom)
            .HasColumnType("date");

        builder.Property(s => s.EffectiveTo)
            .HasColumnType("date");

        builder.Property(s => s.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(s => s.Course)
            .WithMany()
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Speeds up "this instructor's weekly grid" (join through Course) and
        // "all slots for this course" queries.
        builder.HasIndex(s => s.CourseId);
        builder.HasIndex(s => s.DayOfWeek);
    }
}
