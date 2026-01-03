using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Contracts;
using ReservationService.Contracts.Venues;
using ReservationService.Domain;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Venues;

public sealed class CreateVenueHandler
{
    private readonly IVenuesRepository _venuesRepository;

    public CreateVenueHandler(IVenuesRepository venuesRepository)
    {
        _venuesRepository = venuesRepository;
    }

    /// <summary>
    /// Создает площадку со всеми местами
    /// </summary>
    public async Task<Result<Guid, Error>> HandleAsync(CreateVenueRequest request, CancellationToken cancellationToken)
    {
        var venue = Venue.Create(request.Name, request.Prefix, request.SeatsLimit);
        if (venue.IsFailure)
            return venue.Error;

        List<Seat> seats = [];
        foreach (var seatRequest in request.Seats)
        {
            var seatResult = Seat.Create(venue.Value, seatRequest.RowNumber, seatRequest.SeatNumber);
            if (seatResult.IsFailure)
                return seatResult.Error;

            seats.Add(seatResult.Value);
        }

        venue.Value.AddSeats(seats);
        
        await _venuesRepository.AddAsync(venue.Value, cancellationToken);

        return venue.Value.Id.Value;
    }
}
