namespace ReservationService.Contracts;

public record UpdateVenueNameRequest(Guid VenueId, string Name);