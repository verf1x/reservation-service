using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationService.Domain.Events;
using ReservationService.Domain.Venues;
using ReservationService.Infrastructure.Postgres.Converters;

namespace ReservationService.Infrastructure.Postgres.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("events");

        builder.HasKey(e => e.Id)
            .HasName("pk_events");

        builder.Property(e => e.Id)
            .HasConversion(e => e.Value, id => new EventId(id));

        builder.HasOne<Venue>()
            .WithMany()
            .HasForeignKey(e => e.VenueId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.VenueId)
            .HasColumnName("venue_id");

        builder.Property(e => e.Type)
            .HasConversion<string>()
            .HasColumnName("type");

        builder.Property(e => e.Info)
            .HasConversion(new EventInfoConverter());
    }
}