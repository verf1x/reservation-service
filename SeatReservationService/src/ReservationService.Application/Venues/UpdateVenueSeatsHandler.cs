using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Contracts;
using ReservationService.Domain;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Venues;

public sealed class UpdateVenueSeatsHandler
{
    private readonly IVenuesRepository _venuesRepository;

    public UpdateVenueSeatsHandler(IVenuesRepository venuesRepository)
    {
        _venuesRepository = venuesRepository;
    }

    public async Task<Result<Guid, Error>> HandleAsync(
        UpdateVenueSeatsRequest request,
        CancellationToken cancellationToken)
    {
        var venueId = new VenueId(request.Id);

        var venue = await _venuesRepository.GetByIdAsync(venueId, cancellationToken);
        if (venue.IsFailure)
            return venue.Error;

        await _venuesRepository.DeleteSeatsByVenueIdAsync(venueId, cancellationToken);

        List<Seat> seats = [];

        foreach (var seatRequest in request.Seats)
        {
            var seat = Seat.Create(venueId, seatRequest.RowNumber, seatRequest.SeatNumber);
            if (seat.IsFailure)
                return seat.Error;

            seats.Add(seat.Value);
        }
        
        venue.Value.UpdateSeats(seats);

        await _venuesRepository.AddSeatsAsync(seats, cancellationToken);

        await _venuesRepository.SaveChangesAsync(cancellationToken);

        return venueId.Value;
    }
}