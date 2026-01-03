using ReservationService.Domain.Events;

namespace ReservationService.Application;

public interface IReadDbContext
{
    IQueryable<Event> EventsRead { get; }
}