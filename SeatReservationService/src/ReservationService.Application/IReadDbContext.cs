using ReservationService.Domain.Events;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Application;

public interface IReadDbContext
{
    IQueryable<Event> EventsRead { get; }
    
    IQueryable<Venue> VenuesRead { get; }
    
    IQueryable<Seat> SeatsRead { get; }
    
    IQueryable<Reservation> ReservationsRead { get; }
    
    IQueryable<ReservationSeat> ReservationSeatsRead { get; }
}