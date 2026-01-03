using ReservationService.Contracts.Seats;

namespace ReservationService.Contracts.Venues;

public record UpdateVenueSeatsRequest(Guid Id, IEnumerable<UpdateSeatsRequest> Seats);