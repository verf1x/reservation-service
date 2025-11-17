using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservationService.Application.Events;
using ReservationService.Domain;
using ReservationService.Domain.Events;
using EventId = ReservationService.Domain.Events.EventId;

namespace ReservationService.Infrastructure.Postgres.Repositories;

public class EventsRepository : IEventsRepository
{
    private readonly ReservationServiceDbContext _dbContext;
    private readonly ILogger<EventsRepository> _logger;

    public EventsRepository(ReservationServiceDbContext dbContext, ILogger<EventsRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<Event, Error>> GetByIdAsync(EventId eventId, CancellationToken cancellationToken)
    {
        var @event = await _dbContext.Events
            .Include(e => e.Details)
            .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken);

        if (@event is null)
            return Error.Failure("event.not.found", $"Event with ID {eventId.Value} not found.");

        return @event;
    }
}