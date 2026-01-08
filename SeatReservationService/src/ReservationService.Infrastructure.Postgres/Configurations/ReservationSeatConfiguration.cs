using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationService.Domain.Events;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres.Configurations;

public class ReservationSeatConfiguration : IEntityTypeConfiguration<ReservationSeat>
{
    public void Configure(EntityTypeBuilder<ReservationSeat> builder)
    {
        builder.ToTable("reservation_seats");

        builder.HasKey(v => v.Id).HasName("pk_reservation_seats");

        builder.Property(v => v.Id)
            .HasConversion(v => v.Value, id => new ReservationSeatId(id))
            .HasColumnName("id");

        builder.HasOne(rs => rs.Reservation)
            .WithMany(r => r.Seats)
            .HasForeignKey("reservation_id")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Seat>()
            .WithMany()
            .HasForeignKey(rs => rs.SeatId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(rs => rs.SeatId)
            .HasConversion(sid => sid.Value, id => new SeatId(id))
            .HasColumnName("seat_id")
            .IsRequired();

        builder.Property(rs => rs.EventId)
            .HasConversion(eid => eid.Value, id => new EventId(id))
            .HasColumnName("event_id")
            .IsRequired();

        builder.HasIndex(rs => new
            {
                rs.EventId,
                rs.SeatId
            })
            .IsUnique();
    }
}