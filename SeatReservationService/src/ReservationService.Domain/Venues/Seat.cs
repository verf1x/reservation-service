using CSharpFunctionalExtensions;

namespace ReservationService.Domain.Venues;

public record SeatId(Guid Value);

public class Seat
{
    public Seat(SeatId id, int rowNumber, int seatNumber)
    {
        Id = id;
        RowNumber = rowNumber;
        SeatNumber = seatNumber;
    }

    // EF Core
    private Seat()
    {
    }

    public SeatId Id { get; } = null!;

    public VenueId VenueId { get; private set; } = null!;

    public int RowNumber { get; private set; }

    public int SeatNumber { get; private set; }

    public static Result<Seat, Error> Create(int rowNumber, int seatNumber)
    {
        if (rowNumber <= 0 || seatNumber <= 0)
            return Error.Validation(
              "seat.rowNumber.or.seatNumber.invalid",
              "Row number and seat number must be greater than zero",
              null);

        return new Seat(new SeatId(Guid.NewGuid()), rowNumber, seatNumber);
    }
}