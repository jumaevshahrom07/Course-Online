using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Timestamp)
            .HasDefaultValueSql("now()");

        // No FK to AspNetUsers on purpose — the actor or the target entity
        // might get deleted later, and the log entry (with its captured
        // ActorName/Description text) should still read fine on its own.
        builder.HasIndex(a => a.Timestamp);
        builder.HasIndex(a => a.ActorUserId);
        builder.HasIndex(a => a.Action);
    }
}
