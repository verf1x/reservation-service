using CSharpFunctionalExtensions;
using ReservationService.Domain.ValueObjects;

namespace ReservationService.Domain.Venues;

public record VenueId(Guid Value);

public class Venue
{
    private List<Seat> _seats = [];

    private Venue(VenueId id, VenueName name, int seatsLimit)
    {
        Id = id;
        Name = name;
        SeatsLimit = seatsLimit;
    }

    // EF Core
    private Venue()
    {
    }

    public VenueId Id { get; } = null!;

    public VenueName Name { get; private set; } = null!;

    public int SeatsLimit { get; private set; }

    public int SeatsCount => _seats.Count;

    public IReadOnlyList<Seat> Seats => _seats.AsReadOnly();

    public UnitResult<Error> AddSeat(Seat seat)
    {
        if (SeatsCount >= SeatsLimit)
            return Error.Conflict("venue.seats.limit.reached", "");

        _seats.Add(seat);
        return UnitResult.Success<Error>();
    }

    public void AddSeats(IEnumerable<Seat> seats)
    {
        _seats.AddRange(seats);
    }

    public UnitResult<Error> UpdateSeats(IEnumerable<Seat> seats)
    {
        var seatsList = seats.ToList();

        if (seatsList.Count > SeatsLimit)
            return Error.Failure("venue.seats.limit.exceeded", "Number of seats exceeds the seats limit");

        _seats = seatsList.ToList();

        return UnitResult.Success<Error>();
    }

    public void ExpandSeatsLimit(int newLimit)
        => SeatsLimit = newLimit;

    public static Result<Venue, Error> Create(string name, string prefix, int seatsLimit, VenueId? venueId = null)
    {
        if (seatsLimit <= 0)
            return Error.Validation("venue.seats.limit", "Seats limit must be greater than zero", null);

        var venueNameResult = VenueName.Create(name, prefix);
        if (venueNameResult.IsFailure)
            return venueNameResult.Error;

        // var venueSeats = seats.ToList();

        // if (venueSeats.Count < 1)
        //     return Error.Validation("venue.seats.min", "Venue must have at least one seat", null);

        // if (venueSeats.Count > seatsLimit)
        //     return Error.Validation("venue.seats.limit.exceeded", "Number of seats exceeds the seats limit", null);

        return new Venue(venueId ?? new VenueId(Guid.NewGuid()), venueNameResult.Value, seatsLimit);
    }

    public UnitResult<Error> UpdateName(string newName)
    {
        var newVenueNameResult = VenueName.Create(Name.Prefix, newName);
        if (newVenueNameResult.IsFailure)
            return newVenueNameResult.Error;

        Name = newVenueNameResult.Value;

        return UnitResult.Success<Error>();
    }
}