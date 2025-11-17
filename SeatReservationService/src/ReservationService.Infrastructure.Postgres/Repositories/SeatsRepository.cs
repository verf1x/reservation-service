using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservationService.Application.Seats;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres.Repositories;

public class SeatsRepository : ISeatsRepository
{
    private readonly ReservationServiceDbContext _dbContext;
    private readonly ILogger<SeatsRepository> _logger;

    public SeatsRepository(ReservationServiceDbContext dbContext, ILogger<SeatsRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Seat>> GetByIdsAsync(
        IEnumerable<SeatId> seatIds,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Seats
            .Where(s => seatIds.Contains(s.Id)).ToListAsync(cancellationToken);
    }
}