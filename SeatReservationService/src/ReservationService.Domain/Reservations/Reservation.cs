using CSharpFunctionalExtensions;
using ReservationService.Domain.Events;
using ReservationService.Domain.Venues;

namespace ReservationService.Domain.Reservations;

public record ReservationId(Guid Value);

public class Reservation
{
	private readonly List<ReservationSeat> _reservedSeats = [];

	public Reservation(ReservationId id, Guid eventId, Guid userId, IEnumerable<Guid> seatIds)
	{
		Id = id;
		EventId = eventId;
		UserId = userId;
		Status = ReservationStatus.Pending;
		CreatedAt = DateTime.UtcNow;

		var reservedSeats = seatIds
		  .Select(seatId => new ReservationSeat(new ReservationSeatId(Guid.NewGuid()), this, new SeatId(seatId), new EventId(eventId)))
		  .ToList();

		_reservedSeats = reservedSeats;
	}

	// EF Core
	private Reservation()
	{
	}

	public ReservationId Id { get; private set; } = null!;

	public Guid EventId { get; private set; }

	public Guid UserId { get; private set; }

	public ReservationStatus Status { get; private set; }

	public DateTime CreatedAt { get; private set; }

	public IReadOnlyList<ReservationSeat> Seats => _reservedSeats.AsReadOnly();
	
	public static Result<Reservation, Error> Create(
		Guid eventId,
		Guid userId,
		IEnumerable<Guid> seatIds)
	{
		if (eventId == Guid.Empty)
		{
			return Error.Validation("reservation.eventId", "Event ID cannot be empty");
		}

		if (userId == Guid.Empty)
		{
			return Error.Validation("reservation.userId", "User ID cannot be empty");
		}

		var seatIdsList = seatIds?.ToList() ?? [];

		if (seatIdsList.Count == 0)
		{
			return Error.Validation("reservation.seats", "At least one seat must be selected");
		}

		if (seatIdsList.Any(seatId => seatId == Guid.Empty))
		{
			return Error.Validation("reservation.seats", "Seat IDs cannot be empty");
		}

		return new Reservation(new ReservationId(Guid.NewGuid()), eventId, userId, seatIdsList);
	}
}