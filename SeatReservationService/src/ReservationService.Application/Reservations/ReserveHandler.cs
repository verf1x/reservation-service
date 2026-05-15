using System.Data;
using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Application.Events;
using ReservationService.Application.Seats;
using ReservationService.Contracts;
using ReservationService.Contracts.Reservations;
using ReservationService.Domain;
using ReservationService.Domain.Events;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Reservations;

public class ReserveHandler
{
    private readonly IReservationsRepository _reservationsRepository;
    private readonly IEventsRepository _eventsRepository;
    private readonly ISeatsRepository _seatsRepository;
    private readonly ITransactionManager _transactionManager;

    public ReserveHandler(
        IReservationsRepository reservationsRepository,
        IEventsRepository eventsRepository,
        ISeatsRepository seatsRepository,
        ITransactionManager transactionManager)
    {
        _reservationsRepository = reservationsRepository;
        _eventsRepository = eventsRepository;
        _seatsRepository = seatsRepository;
        _transactionManager = transactionManager;
    }

    public async Task<Result<Guid, Error>> HandleAsync(
        ReserveRequest request,
        CancellationToken cancellationToken)
    {
        // Бронирование мест на мероприятии

        // 1. Валидация input параметров

        var transactionScopeResult = await _transactionManager.BeginTransactionAsync(
            cancellationToken,
            IsolationLevel.RepeatableRead);

        if (transactionScopeResult.IsFailure)
            return transactionScopeResult.Error;

        await using var transactionScope = transactionScopeResult.Value;

        // 2. Доступно ли мероприятие для бронирования? Проверить даты. Проверить статус.

        var eventId = new EventId(request.EventId);

        var (_, isFailure, @event, error) = await _eventsRepository.GetByIdWithLockAsync(eventId, cancellationToken);
        if (isFailure)
        {
            await transactionScope.RollbackAsync(cancellationToken);
            return error;
        }

        var reservedSeatsCount = await _reservationsRepository.GetReservedSeatsCountAsync(
            request.EventId,
            cancellationToken);

        if (!@event.IsAvailableForReservation(reservedSeatsCount + request.SeatIds.Count()))
        {
            await transactionScope.RollbackAsync(cancellationToken);
            return Error.Failure("event.not.available", "Event is not available for reservation.");
        }

        // 3. Проверить, что места преналлежат мероприятию и площадке

        var seatIds = request.SeatIds.Select(id => new SeatId(id)).ToList();
        var seats = await _seatsRepository.GetByIdsAsync(seatIds, cancellationToken);

        if (seats.Any(seat => seat.VenueId != @event.VenueId) || seats.Count == 0)
        {
            await transactionScope.RollbackAsync(cancellationToken);
            return Error.Conflict(
                "seats.invalid",
                "One or more seats are invalid for the event's venue.");
        }

        // 4. Проверить, что места не забронированы

        // bool isSeatsReserved =
        //     await _reservationsRepository.AnySeatsAlreadyReservedAsync(request.EventId, seatIds, cancellationToken);
        // if (isSeatsReserved)
        // {
        //     return Error.Conflict(
        //         "seats.invalid",
        //         "One or more seats are invalid for the event's venue.");
        // }

        // Создать Reservation с ReservedSeats

        var reservationResult = Reservation.Create(request.EventId, request.UserId, request.SeatIds);
        if (reservationResult.IsFailure)
        {
            await transactionScope.RollbackAsync(cancellationToken);
            return reservationResult.Error;
        }

        // Сохранить бронирование в базу данных

        var result = await _reservationsRepository.AddAsync(reservationResult.Value, cancellationToken);
        if (result.IsFailure)
        {
            await transactionScope.RollbackAsync(cancellationToken);
            return result.Error;
        }

        @event.Details.ReserveSeat();

        var saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
        {
            await transactionScope.RollbackAsync(cancellationToken);
            return saveResult.Error;
        }

        var commitedResult = await transactionScope.CommitAsync(cancellationToken);
        if (commitedResult.IsFailure)
        {
            await transactionScope.RollbackAsync(cancellationToken);
            return commitedResult.Error;
        }

        return reservationResult.Value.Id.Value;
    }
}