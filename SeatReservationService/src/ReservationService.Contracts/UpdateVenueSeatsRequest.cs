using ReservationService.Application.Venues;

namespace ReservationService.Contracts;

public record UpdateVenueSeatsRequest(Guid Id, IEnumerable<UpdateSeatsRequest> Seats);