using CSharpFunctionalExtensions;
using ReservationService.Domain;
using ReservationService.Domain.Events;

namespace ReservationService.Application.Events;

public interface IEventsRepository
{
    Task<Result<Event, Error>> GetByIdWithLockAsync(EventId eventId, CancellationToken cancellationToken);
}