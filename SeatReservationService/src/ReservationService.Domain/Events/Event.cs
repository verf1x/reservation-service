using ReservationService.Domain.Venues;

namespace ReservationService.Domain.Events;

public record EventId(Guid Value);

public class Event
{
    public Event(EventId id, VenueId venueId, EventDetails eventDetails, string name, DateTime date, IEventInfo info)
    {
        Id = id;
        VenueId = venueId;
        Details = eventDetails;
        Name = name;
        Date = date;
        Info = info;
    }

    // EF Core
    private Event()
    {
    }

    public EventId Id { get; private set; } = null!;

    public EventDetails Details { get; private set; } = null!;

    public VenueId VenueId { get; set; } = null!;

    public string Name { get; private set; } = null!;

    public EventType Type { get; private set; }

    public DateTime Date { get; private set; }

    public IEventInfo Info { get; private set; } = null!;
}

public enum EventType
{
    Concert,
    Conference,
    Online
}

public interface IEventInfo;

public record ConcertInfo(string Performer) : IEventInfo;

public record ConferenceInfo(string Speaker, string Topic) : IEventInfo;

public record OnlineInfo(string Url) : IEventInfo;