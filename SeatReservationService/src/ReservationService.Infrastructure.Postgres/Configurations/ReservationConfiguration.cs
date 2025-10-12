using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationService.Domain.Reservations;

namespace ReservationService.Infrastructure.Postgres.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations");

        builder.HasKey(e => e.Id).HasName("pk_reservations");

        builder.Property(e => e.Id)
            .HasConversion(e => e.Value, id => new ReservationId(id));

        // builder.HasMany(r => r.Seats)
        //     .WithOne()
        //     .HasForeignKey("reservation_id")
        //     .IsRequired()
        //     .OnDelete(DeleteBehavior.Cascade);
    }
}