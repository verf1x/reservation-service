namespace ReservationService.Domain.Events;

public class Event
{
    public Event(Guid id, Guid venueId, EventDetails eventDetails, string name, DateTime date)
    {
        Id = id;
        VenueId = venueId;
        Details = eventDetails;
        Name = name;
        Date = date;
    }

    public Guid Id { get; private set; }

    public EventDetails Details { get; private set; }

    public Guid VenueId { get; set; }

    public string Name { get; private set; }

    public DateTime Date { get; private set; }
}