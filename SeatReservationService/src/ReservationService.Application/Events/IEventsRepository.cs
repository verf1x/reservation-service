using CSharpFunctionalExtensions;
using ReservationService.Domain;
using ReservationService.Domain.Events;

namespace ReservationService.Application.Events;

public interface IEventsRepository
{
    Task<Result<Event, Error>> GetByIdAsync(EventId eventId, CancellationToken cancellationToken);
}