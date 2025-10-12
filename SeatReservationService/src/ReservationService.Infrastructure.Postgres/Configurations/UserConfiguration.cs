using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationService.Domain;

namespace ReservationService.Infrastructure.Postgres.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id).HasName("pk_users");

        builder.Property(u => u.Id)
            .HasColumnName("id");

        builder.OwnsOne(u => u.Details, db =>
        {
            db.ToJson("details");

            db.OwnsMany(d => d.Socials, sb =>
            {
                sb.Property(s => s.Name).IsRequired().HasMaxLength(LengthConstants.Length500).HasColumnName("name");
                sb.Property(s => s.Url).IsRequired().HasMaxLength(LengthConstants.Length500).HasColumnName("url"); ;
            });

            db.Property(d => d.Description).HasMaxLength(LengthConstants.Length500).HasColumnName("description");
        });
    }
}