using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Domain;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Venues;

public record UpdateVenueSeatsRequest(Guid VenueId, IEnumerable<UpdateSeatRequest> Seats);

public class UpdateVenueSeatsHandler
{
    private readonly IVenuesRepository _venuesRepository;

    public UpdateVenueSeatsHandler(IVenuesRepository venuesRepository)
    {
        _venuesRepository = venuesRepository;
    }

    public async Task<Result<Guid, Error>> HandleAsync(UpdateVenueSeatsRequest request, CancellationToken cancellationToken)
    {
        var venueId = new VenueId(request.VenueId);

        await _venuesRepository.DeleteSeatsByVenueAsync(venueId, cancellationToken);

        List<Seat> seats = [];
        foreach (var seatRequest in request.Seats)
        {
            var seat = Seat.Create(venueId, seatRequest.RowNumber, seatRequest.SeatNumber);

            if (seat.IsFailure)
            {
                return seat.Error;
            }
            
            seats.Add(seat.Value);
        }

        await _venuesRepository.AddSeatsToVenueAsync(seats, cancellationToken);
        
        await _venuesRepository.Save();

        return venueId.Value;
    }
}