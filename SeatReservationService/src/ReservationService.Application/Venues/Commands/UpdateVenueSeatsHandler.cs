using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Contracts;
using ReservationService.Contracts.Venues;
using ReservationService.Domain;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Venues;

public sealed class UpdateVenueSeatsHandler
{
    private readonly IVenuesRepository _venuesRepository;
    private readonly ITransactionManager _transactionManager;

    public UpdateVenueSeatsHandler(
        IVenuesRepository venuesRepository,
        ITransactionManager transactionManager)
    {
        _venuesRepository = venuesRepository;
        _transactionManager = transactionManager;
    }

    public async Task<Result<Guid, Error>> HandleAsync(UpdateVenueSeatsRequest request,
        CancellationToken cancellationToken)
    {
        var venueId = new VenueId(request.Id);

        var transactionScopeResult = await _transactionManager.BeginTransactionAsync(cancellationToken);
        if (transactionScopeResult.IsFailure)
            return transactionScopeResult.Error;

        await using var transactionScope = transactionScopeResult.Value;

        var venue = await _venuesRepository.GetByIdAsync(venueId, cancellationToken);

        if (venue.IsFailure)
        {
            await transactionScope.RollbackAsync(cancellationToken);
            return venue.Error;
        }

        List<Seat> seats = [];
        foreach (var seatRequest in request.Seats)
        {
            var seat = Seat.Create(venueId, seatRequest.RowNumber, seatRequest.SeatNumber);

            if (seat.IsFailure)
            {
                await transactionScope.RollbackAsync(cancellationToken);
                return seat.Error;
            }

            seats.Add(seat.Value);
        }

        venue.Value.UpdateSeats(seats);

        await _venuesRepository.DeleteSeatsByVenueIdAsync(venueId, cancellationToken);

        await _transactionManager.SaveChangesAsync(cancellationToken);

        var commitedResult = await transactionScope.CommitAsync(cancellationToken);
        if (commitedResult.IsFailure)
            return commitedResult.Error;


        return venueId.Value;
    }
}