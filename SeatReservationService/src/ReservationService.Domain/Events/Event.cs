using CSharpFunctionalExtensions;
using ReservationService.Domain.Venues;

namespace ReservationService.Domain.Events;

public record EventId(Guid Value);

public class Event
{
    private Event(
        EventId id,
        VenueId venueId,
        EventDetails eventDetails,
        string name,
        DateTime date,
        DateTime startDate,
        DateTime endDate,
        IEventInfo info,
        EventType type)
    {
        Id = id;
        VenueId = venueId;
        Details = eventDetails;
        Name = name;
        Date = date;
        StartDate = startDate;
        EndDate = endDate;
        Info = info;
        Status = EventStatus.Scheduled;
        Type = type;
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

    public DateTime StartDate { get; private set; }

    public DateTime EndDate { get; private set; }

    public EventStatus Status { get; private set; }

    public IEventInfo Info { get; private set; } = null!;

    public bool IsAvailableForReservation(int capacitySum) 
        => Status is EventStatus.Scheduled && StartDate > DateTime.UtcNow && capacitySum <= Details.Capacity;

    private static Result<EventDetails, Error> Validate(
        string name,
        DateTime date,
        DateTime startDate,
        DateTime endDate,
        int capacity,
        string description)
    {
        if (startDate >= endDate || startDate <= DateTime.UtcNow || endDate <= DateTime.UtcNow)
        {
            return Error.Validation("event.dates", "Invalid event dates");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Error.Validation("event.name", "Event name cannot be empty");
        }

        if (date < DateTime.UtcNow)
        {
            return Error.Validation("event.dates", "Invalid event dates");
        }

        if (capacity <= 0)
        {
            return Error.Validation("event.capacity", "Event capacity must be greater than zero");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            return Error.Validation("event.description", "Event description cannot be empty");
        }

        return new EventDetails(capacity, description);
    }

    public static Result<Event, Error> CreateConcert(
        VenueId venueId,
        string name,
        DateTime eventDate,
        DateTime startDate,
        DateTime endDate,
        int capacity,
        string description,
        string performer)
    {
        var detailsResult = Validate(name, startDate, endDate, eventDate, capacity, description);
        if (detailsResult.IsFailure)
        {
            return detailsResult.Error;
        }

        if (string.IsNullOrWhiteSpace(performer))
        {
            return Error.Validation("event.performer", "Performer cannot be empty");
        }

        var concertInfo = new ConcertInfo(performer);

        return new Event(
            new EventId(Guid.NewGuid()),
            venueId,
            detailsResult.Value,
            name,
            eventDate,
            startDate,
            endDate,
            concertInfo,
            EventType.Concert);
    }

    public static Result<Event, Error> CreateConference(
        VenueId venueId,
        string name,
        DateTime eventDate,
        DateTime startDate,
        DateTime endDate,
        int capacity,
        string description,
        string speaker,
        string topic)
    {
        var detailsResult = Validate(name, eventDate, startDate, endDate, capacity, description);
        if (detailsResult.IsFailure)
        {
            return detailsResult.Error;
        }

        if (string.IsNullOrWhiteSpace(speaker))
        {
            return Error.Validation("event.speaker", "Speaker cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(topic))
        {
            return Error.Validation("event.topic", "Topic cannot be empty");
        }

        var conferenceInfo = new ConferenceInfo(speaker, topic);

        return new Event(
            new EventId(Guid.NewGuid()),
            venueId,
            detailsResult.Value,
            name,
            eventDate,
            startDate,
            endDate,
            conferenceInfo,
            EventType.Conference);
    }

    public static Result<Event, Error> CreateOnline(
        VenueId venueId,
        string name,
        DateTime eventDate,  
        DateTime startDate,
        DateTime endDate,
        int capacity,
        string description,
        string url)
    {
        var detailsResult = Validate(name, eventDate, startDate, endDate, capacity, description);
        if (detailsResult.IsFailure)
        {
            return detailsResult.Error;
        }

        if (string.IsNullOrWhiteSpace(url))
        {
            return Error.Validation("event.url", "URL cannot be empty");
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out _))
        {
            return Error.Validation("event.url", "URL is not valid"); 
        }

        var onlineInfo = new OnlineInfo(url);

        return new Event(
            new EventId(Guid.NewGuid()),
            venueId,
            detailsResult.Value,
            name,
            eventDate,
            startDate,
            endDate,
            onlineInfo,
            EventType.Online);
    }
}

public enum EventType
{
    Concert,
    Conference,
    Online
}

public enum EventStatus
{
    Scheduled,
    Ongoing,
    Completed,
    Cancelled
}

public interface IEventInfo;

public record ConcertInfo(string Performer) : IEventInfo;

public record ConferenceInfo(string Speaker, string Topic) : IEventInfo;

public record OnlineInfo(string Url) : IEventInfo;