using System.Data;

namespace ReservationService.Infrastructure.Postgres.Database;

public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken);
}