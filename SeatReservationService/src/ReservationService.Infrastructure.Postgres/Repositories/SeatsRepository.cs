using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservationService.Application.Seats;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;
using EventId = ReservationService.Domain.Events.EventId;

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

    public async Task<IReadOnlyList<Seat>> GeAvailableSeatsAsync(
        VenueId venueId,
        EventId eventId,
        int? rowNumber,
        CancellationToken cancellationToken)
    {
        var seats = await _dbContext.Seats
            .Where(s => s.VenueId == venueId)
            .Where(s => rowNumber.HasValue && s.RowNumber == rowNumber.Value)
            .Where(s => !_dbContext.ReservationSeats.Any(rs =>
                rs.SeatId == s.Id &&
                rs.EventId == eventId.Value &&
                (rs.Reservation.Status == ReservationStatus.Confirmed ||
                 rs.Reservation.Status == ReservationStatus.Pending)))
            .ToListAsync(cancellationToken);

        return seats;
    }
}