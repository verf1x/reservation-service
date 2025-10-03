using CSharpFunctionalExtensions;

namespace ReservationService.Domain.Venues;

public class Venue
{
    private readonly List<Seat> _seats;

    public Venue(Guid id, string name, int seatsLimit, IEnumerable<Seat> seats)
    {
        Id = id;
        Name = name;
        SeatsLimit = seatsLimit;
        _seats = seats.ToList();
    }

    public Guid Id { get; }

    public string Name { get; private set; }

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