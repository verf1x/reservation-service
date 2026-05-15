using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Application.Events;
using ReservationService.Application.Seats;
using ReservationService.Contracts.Reservations;
using ReservationService.Domain;
using ReservationService.Domain.Events;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Reservations.Commands;

public class ReserveAdjacentSeatsHandler
{
    private readonly ISeatsRepository _seatsRepository;
    private readonly IReservationsRepository _reservationsRepository;
    private readonly IEventsRepository _eventsRepository;
    private readonly ITransactionManager _transactionManager;

    public ReserveAdjacentSeatsHandler(
        ISeatsRepository seatsRepository,
        IReservationsRepository reservationsRepository,
        IEventsRepository eventsRepository,
        ITransactionManager transactionManager)
    {
        _seatsRepository = seatsRepository;
        _reservationsRepository = reservationsRepository;
        _eventsRepository = eventsRepository;
        _transactionManager = transactionManager;
    }

    public async Task<Result<Guid, Error>> HandleAsync(
        ReserveAdjacentSeatsRequest request,
        CancellationToken cancellationToken)
    {
        if (request.RequiredSeatsCount <= 0)
        {
            return Error.Validation(
                "required.seats.count.invalid",
                "The required seats count must be greater than zero.");
        }

        if (request.RequiredSeatsCount > 10)
        {
            return Error.Validation(
                "required.seats.count.exceeds.limit",
                "The required seats count exceeds the maximum limit of 10.");
        }

        var transactionResult = await _transactionManager.BeginTransactionAsync(cancellationToken);

        if (transactionResult.IsFailure)
            return transactionResult.Error;

        await using var transaction = transactionResult.Value;

        var (_, isFailure, @event, error) = await _eventsRepository
            .GetByIdWithLockAsync(new EventId(request.EventId), cancellationToken);

        if (isFailure)
            return error;

        var availableAdjacentSeats = await _seatsRepository.GeAvailableSeatsAsync(
            new VenueId(request.VenueId),
            new EventId(request.EventId),
            request.PreferredRowNumber,
            cancellationToken);

        if (availableAdjacentSeats.Count == 0)
            return Error.NotFound("no.available.seats", "No available seats found.");

        var selectedSeats = request.PreferredRowNumber.HasValue
            ? AdjacentSeatsFinder.FindAdjacentSeatsInPreferredRow(
                availableAdjacentSeats,
                request.RequiredSeatsCount,
                request.PreferredRowNumber.Value)
            : AdjacentSeatsFinder.FindBestAdjacentSeats(availableAdjacentSeats, request.RequiredSeatsCount);

        if (selectedSeats.Count == 0)
        {
            return Error.NotFound(
                "no.adjacent.seats",
                $"Could not find {request.RequiredSeatsCount} adjacent seats matching the request.");
        }
        else if (selectedSeats.Count < request.RequiredSeatsCount)
        {
            return Error.NotFound(
                "insufficient.adjacent.seats",
                $"Only found {selectedSeats.Count} adjacent seats, which is less than the required {request.RequiredSeatsCount}.");
        }

        var seatIds = selectedSeats.Select(s => s.Id).ToList();

        var reservationResult = Reservation.Create(
            request.EventId,
            request.UserId,
            seatIds.Select(id => id.Value));

        if (reservationResult.IsFailure)
            return reservationResult.Error;

        var reservation = reservationResult.Value;

        var addResult = await _reservationsRepository.AddAsync(reservation, cancellationToken);

        if (addResult.IsFailure)
            return addResult.Error;

        var commitResult = await transaction.CommitAsync(cancellationToken);

        if (commitResult.IsFailure)
            return commitResult.Error;

        return addResult.Value;
    }
}