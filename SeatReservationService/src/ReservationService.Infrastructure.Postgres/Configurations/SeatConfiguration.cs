using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("seats");

        builder.HasKey(v => v.Id).HasName("pk_seats");

        builder.Property(v => v.Id)
            .HasConversion(v => v.Value, id => new SeatId(id))
            .HasColumnName("id");

        builder.Property(v => v.RowNumber)
            .HasColumnName("row_number");
        
        builder.Property(v => v.VenueId)
            .HasColumnName("venue_id")
            .HasConversion(v => v.Value, id => new VenueId(id));

        builder.Property(v => v.SeatNumber)
            .HasColumnName("seat_number");
    }
}
