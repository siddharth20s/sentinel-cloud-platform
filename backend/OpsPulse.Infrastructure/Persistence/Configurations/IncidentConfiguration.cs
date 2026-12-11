
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Infrastructure.Persistence.Configurations;

public sealed class IncidentConfiguration
    : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.ToTable("Incidents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.ServiceName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Fingerprint)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.Severity)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.AssignedTo)
            .HasMaxLength(200);

        builder.Property(x => x.OccurrenceCount)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasIndex(x => new
        {
            x.ServiceName,
            x.Fingerprint,
            x.Status
        });

        builder.HasIndex(x => x.CreatedAtUtc);

        builder.HasIndex(x => x.SlaDueAtUtc);
    }
}
