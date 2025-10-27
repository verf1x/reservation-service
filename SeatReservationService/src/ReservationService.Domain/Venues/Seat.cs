using CSharpFunctionalExtensions;

namespace ReservationService.Domain.Venues;

public record SeatId(Guid Value);

public class Seat
{
    public Seat(SeatId id, Venue venue, int rowNumber, int seatNumber)
    {
        Id = id;
        Venue = venue;
        RowNumber = rowNumber;
        SeatNumber = seatNumber;
    }
    
    private Seat(SeatId id, VenueId venueId, int rowNumber, int seatNumber)
    {
        Id = id;
        VenueId = venueId;
        RowNumber = rowNumber;
        SeatNumber = seatNumber;
    }


    // EF Core
    private Seat()
    {
    }

    public SeatId Id { get; } = null!;

    public Venue Venue { get; private set; } = null!;

    public VenueId VenueId { get; private set; } = null!;

    public int RowNumber { get; private set; }

    public int SeatNumber { get; private set; }
    
    public static Result<Seat, Error> Create(VenueId venueId, int rowNumber, int seatNumber)
    {
        if (rowNumber <= 0 || seatNumber <= 0)
            return Error.Validation(
                "seat.rowNumber.or.seatNumber.invalid",
                "Row number and seat number must be greater than zero",
                null);

        return new Seat(new SeatId(Guid.NewGuid()), venueId, rowNumber, seatNumber);
    }

    public static Result<Seat, Error> Create(Venue venue, int rowNumber, int seatNumber)
    {
        if (rowNumber <= 0 || seatNumber <= 0)
            return Error.Validation(
              "seat.rowNumber.or.seatNumber.invalid",
              "Row number and seat number must be greater than zero",
              null);

        return new Seat(new SeatId(Guid.NewGuid()), venue, rowNumber, seatNumber);
    }
}