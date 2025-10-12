using CSharpFunctionalExtensions;
using ReservationService.Domain.ValueObjects;

namespace ReservationService.Domain.Venues;

public record VenueId(Guid Value);

public class Venue
{
    private readonly List<Seat> _seats = [];

    public Venue(VenueId id, VenueName name, int seatsLimit, IEnumerable<Seat> seats)
    {
        Id = id;
        Name = name;
        SeatsLimit = seatsLimit;
        _seats = [.. seats];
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

    public void ExpandSeatsLimit(int newLimit)
        => SeatsLimit = newLimit;
}