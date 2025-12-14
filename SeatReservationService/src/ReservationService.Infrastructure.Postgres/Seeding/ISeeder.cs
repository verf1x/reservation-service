namespace ReservationService.Infrastructure.Postgres.Seeding;

public interface ISeeder
{
    Task SeedAsync();
}