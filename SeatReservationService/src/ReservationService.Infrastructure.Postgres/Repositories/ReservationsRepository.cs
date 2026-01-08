using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservationService.Application.Reservations;
using ReservationService.Domain;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres.Repositories;

public class ReservationsRepository : IReservationsRepository
{
    private readonly ReservationServiceDbContext _dbContext;
    private readonly ILogger<ReservationsRepository> _logger;

    public ReservationsRepository(ReservationServiceDbContext dbContext, ILogger<ReservationsRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<Guid, Error>> AddAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        try
        {
            _dbContext.Reservations.Add(reservation);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return reservation.Id.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding reservation with ID {ReservationId}", reservation.Id.Value);
            return Error.Failure("reservation.add.failed", "Failed to add reservation.");
        }
    }

    public async Task<bool> AnySeatsAlreadyReservedAsync(
        Guid eventId,
        IEnumerable<Guid> seatIds,
        CancellationToken cancellationToken)
    {
        var hasReservedSeats = await _dbContext.Reservations
            .Where(r => r.EventId == eventId)
            .Where(r => r.Seats.Any(rs => seatIds.Contains(rs.SeatId.Value)))
            .AnyAsync(cancellationToken);

        return hasReservedSeats;
    }

    public async Task<int> GetReservedSeatsCountAsync(
        Guid eventId,
        CancellationToken cancellationToken)
    {
        await _dbContext.Database.ExecuteSqlAsync(
            $"""SELECT "Capacity" FROM events_details WHERE event_id = {eventId} FOR UPDATE""",
            cancellationToken);

        return await _dbContext.Reservations
            .Where(r => r.EventId == eventId)
            .Where(r => r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Pending)
            .SelectMany(r => r.Seats)
            .CountAsync(cancellationToken);
    }
}