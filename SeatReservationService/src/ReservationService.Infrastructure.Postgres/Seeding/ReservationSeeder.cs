using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReservationService.Domain.Events;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Infrastructure.Postgres.Seeding;

public class ReservationSeeder : ISeeder
{
    private readonly ReservationServiceDbContext _dbContext;
    private readonly ILogger<ReservationSeeder> _logger;
    private readonly Random _random = new();

    private const int VenuesCount = 500;
    private const int MinSeatsPerVenue = 50;
    private const int MaxSeatsPerVenue = 500;
    private const int EventsCount = 5000;
    private const int ReservationsCount = 20000;
    private const int MinSeatsPerReservation = 1;
    private const int MaxSeatsPerReservation = 5;
    private const int VenueBatchSize = 10;
    private const int EventBatchSize = 100;
    private const int ReservationBatchSize = 500;

    private readonly string[] _venueNames =
    {
        "Grand Theater", "Central Arena", "City Hall", "Music Palace", "Concert Stadium",
        "Opera House", "Sports Complex", "Exhibition Center", "Convention Hall", "Art Gallery",
        "Amphitheater", "Auditorium", "Community Center", "Event Plaza", "Performance Hall"
    };

    private readonly string[] _venuePrefixes =
    {
        "GT", "CA", "CH", "MP", "CS", "OH", "SC", "EC", "CNV", "AG",
        "AMF", "AUD", "CC", "EP", "PH"
    };

    private readonly string[] _concertGenres =
    {
        "Rock", "Jazz", "Classical", "Pop", "Electronic", "Hip-Hop",
        "Country", "Metal", "Blues", "Indie", "Folk", "R&B"
    };

    private readonly string[] _conferenceDepartments =
    {
        "Technology", "Healthcare", "Education", "Business", "Marketing",
        "Finance", "Engineering", "Science", "Design", "Innovation"
    };

    private readonly string[] _conferenceTopics =
    {
        "Digital Transformation", "Cloud Computing", "Artificial Intelligence",
        "Sustainable Development", "Leadership", "Future Trends", "Innovation",
        "Data Analytics", "Cybersecurity", "Blockchain"
    };

    private readonly string[] _firstNames =
    {
        "John", "Jane", "Michael", "Sarah", "David", "Emily", "Robert", "Lisa",
        "James", "Mary", "William", "Patricia", "Richard", "Jennifer", "Thomas"
    };

    private readonly string[] _lastNames =
    {
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller",
        "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez", "Wilson", "Anderson"
    };

    private readonly string[] _domains =
    {
        "example.com", "event.com", "online.net", "stream.io", "live.tv"
    };

    private readonly string[] _descriptionTemplates =
    {
        "Join us for an amazing experience that you won't forget.",
        "Don't miss this spectacular event with world-class performers.",
        "An unforgettable evening of entertainment awaits you.",
        "Experience the best in live performance and entertainment.",
        "A must-see event that brings together the finest talent."
    };

    public ReservationSeeder(ReservationServiceDbContext dbContext, ILogger<ReservationSeeder> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        _logger.LogInformation("Starting reservation data seeding...");

        try
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                await ClearDatabaseAsync();

                var venues = await SeedVenuesAsync();
                var events = await SeedEventsAsync(venues);
                await SeedReservationsAsync(events, venues);

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Reservation data seeding completed successfully.");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding reservation data.");
            throw;
        }
    }

    private async Task ClearDatabaseAsync()
    {
        _logger.LogInformation("Clearing database tables...");

        await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM \"reservation_seats\"");
        await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM \"reservations\"");
        await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM \"events_details\"");
        await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM \"events\"");
        await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM \"seats\"");
        await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM \"venues\"");

        _logger.LogInformation("Database cleared successfully.");
    }

    private async Task<List<Venue>> SeedVenuesAsync()
    {
        _logger.LogInformation($"Seeding {VenuesCount} venues...");

        var allVenues = new List<Venue>();
        var currentBatch = new List<Venue>();

        for (int i = 0; i < VenuesCount; i++)
        {
            var venueName = _venueNames[i % _venueNames.Length];
            var venuePrefix = _venuePrefixes[i % _venuePrefixes.Length];

            if (i >= _venueNames.Length)
                venueName = $"{venueName} {i / _venueNames.Length + 1}";

            var seatsLimit = _random.Next(MinSeatsPerVenue, MaxSeatsPerVenue + 1);

            var venueResult = Venue.Create(venueName, venuePrefix, seatsLimit);
            if (venueResult.IsFailure)
            {
                _logger.LogWarning($"Failed to create venue: {venueResult.Error.Message}");
                continue;
            }

            var venue = venueResult.Value;
            var seats = GenerateSeats(venue, seatsLimit);
            venue.AddSeats(seats);

            currentBatch.Add(venue);

            if (currentBatch.Count >= VenueBatchSize || i == VenuesCount - 1)
            {
                await _dbContext.Venues.AddRangeAsync(currentBatch);
                await _dbContext.SaveChangesAsync();

                allVenues.AddRange(currentBatch);
                _logger.LogInformation($"Saved batch of {currentBatch.Count} venues. Total: {allVenues.Count}");

                currentBatch.Clear();
            }
        }

        _logger.LogInformation($"Successfully seeded {allVenues.Count} venues with seats.");

        return allVenues;
    }

    private List<Seat> GenerateSeats(Venue venue, int seatsLimit)
    {
        var seats = new List<Seat>();
        var rowsCount = _random.Next(5, 20);
        var seatsPerRow = seatsLimit / rowsCount;
        var remainingSeats = seatsLimit % rowsCount;

        for (int row = 1; row <= rowsCount; row++)
        {
            var seatsInThisRow = seatsPerRow;
            if (row == rowsCount)
                seatsInThisRow += remainingSeats;

            for (int seatNum = 1; seatNum <= seatsInThisRow; seatNum++)
            {
                var seatResult = Seat.Create(venue.Id, row, seatNum);
                if (seatResult.IsSuccess)
                {
                    seats.Add(seatResult.Value);
                }
            }
        }

        return seats;
    }

    private async Task<List<Event>> SeedEventsAsync(List<Venue> venues)
    {
        _logger.LogInformation($"Seeding {EventsCount} events...");

        var allEvents = new List<Event>();
        var currentBatch = new List<Event>();

        for (int i = 0; i < EventsCount; i++)
        {
            var venue = venues[_random.Next(venues.Count)];
            var eventType = (EventType)_random.Next(0, 3);
            var eventName = GenerateEventName(eventType, i);
            var daysAhead = _random.Next(1, 180);
            var eventDate = DateTime.UtcNow.AddDays(daysAhead);
            var startDate = eventDate.AddHours(-2);
            var hoursLength = _random.Next(2, 8);
            var endDate = eventDate.AddHours(hoursLength);
            var capacity = venue.SeatsCount;
            var description = _descriptionTemplates[_random.Next(_descriptionTemplates.Length)];

            Event? eventEntity = null;

            switch (eventType)
            {
                case EventType.Concert:
                    var performer = GenerateFullName();
                    var concertResult = Event.CreateConcert(
                        venue.Id,
                        eventName,
                        eventDate,
                        startDate,
                        endDate,
                        capacity,
                        description,
                        performer);

                    if (concertResult.IsSuccess)
                        eventEntity = concertResult.Value;
                    break;

                case EventType.Conference:
                    var speaker = GenerateFullName();
                    var topic = _conferenceTopics[_random.Next(_conferenceTopics.Length)];
                    var conferenceResult = Event.CreateConference(
                        venue.Id,
                        eventName,
                        eventDate,
                        startDate,
                        endDate,
                        capacity,
                        description,
                        speaker,
                        topic);

                    if (conferenceResult.IsSuccess)
                        eventEntity = conferenceResult.Value;
                    break;

                case EventType.Online:
                    var url = GenerateUrl();
                    var onlineResult = Event.CreateOnline(
                        venue.Id,
                        eventName,
                        eventDate,
                        startDate,
                        endDate,
                        capacity,
                        description,
                        url);

                    if (onlineResult.IsSuccess)
                        eventEntity = onlineResult.Value;
                    break;
            }

            if (eventEntity != null)
            {
                currentBatch.Add(eventEntity);
            }
            else
            {
                _logger.LogWarning($"Failed to create event of type {eventType}");
            }

            if (currentBatch.Count >= EventBatchSize || i == EventsCount - 1)
            {
                await _dbContext.Events.AddRangeAsync(currentBatch);
                await _dbContext.SaveChangesAsync();

                allEvents.AddRange(currentBatch);
                _logger.LogInformation($"Saved batch of {currentBatch.Count} events. Total: {allEvents.Count}");

                currentBatch.Clear();
            }
        }

        _logger.LogInformation($"Successfully seeded {allEvents.Count} events.");

        return allEvents;
    }

    private string GenerateEventName(EventType eventType, int index)
    {
        return eventType switch
        {
            EventType.Concert => $"{_concertGenres[index % _concertGenres.Length]} Concert Night {index + 1}",
            EventType.Conference => $"{_conferenceDepartments[index % _conferenceDepartments.Length]} Conference {DateTime.UtcNow.Year + index % 2}",
            EventType.Online => $"Online Event Series {index + 1}",
            _ => $"Event {index + 1}"
        };
    }

    private string GenerateFullName()
    {
        var firstName = _firstNames[_random.Next(_firstNames.Length)];
        var lastName = _lastNames[_random.Next(_lastNames.Length)];
        return $"{firstName} {lastName}";
    }

    private string GenerateUrl()
    {
        var domain = _domains[_random.Next(_domains.Length)];
        var path = Guid.NewGuid().ToString("N").Substring(0, 8);
        return $"https://{domain}/event/{path}";
    }

    private async Task SeedReservationsAsync(List<Event> events, List<Venue> venues)
    {
        _logger.LogInformation($"Seeding {ReservationsCount} reservations...");

        var allReservations = new List<Reservation>();
        var currentBatch = new List<Reservation>();

        var venueSeatsMap = venues.ToDictionary(
            v => v.Id.Value,
            v => _dbContext.Seats.Where(s => s.VenueId == v.Id).ToList()
        );

        var reservedSeatsPerEvent = new Dictionary<Guid, HashSet<Guid>>();

        for (int i = 0; i < ReservationsCount; i++)
        {
            var eventEntity = events[_random.Next(events.Count)];
            var userId = Guid.NewGuid();

            if (!venueSeatsMap.TryGetValue(eventEntity.VenueId.Value, out var availableSeats) || !availableSeats.Any())
            {
                _logger.LogWarning($"No seats available for venue {eventEntity.VenueId.Value}");
                continue;
            }

            if (!reservedSeatsPerEvent.TryGetValue(eventEntity.Id.Value, out var reservedSeats))
            {
                reservedSeats = new HashSet<Guid>();
                reservedSeatsPerEvent[eventEntity.Id.Value] = reservedSeats;
            }

            var unreservedSeats = availableSeats
                .Where(s => !reservedSeats.Contains(s.Id.Value))
                .ToList();

            if (!unreservedSeats.Any())
            {
                _logger.LogWarning($"All seats are already reserved for event {eventEntity.Id.Value}");
                continue;
            }

            var seatsToReserve = _random.Next(MinSeatsPerReservation,
                Math.Min(MaxSeatsPerReservation, unreservedSeats.Count) + 1);

            var selectedSeats = unreservedSeats
                .OrderBy(x => _random.Next())
                .Take(seatsToReserve)
                .Select(s => s.Id.Value)
                .ToList();

            foreach (var seatId in selectedSeats)
            {
                reservedSeats.Add(seatId);
            }

            var reservationResult = Reservation.Create(
                eventEntity.Id.Value,
                userId,
                selectedSeats);

            if (reservationResult.IsSuccess)
            {
                currentBatch.Add(reservationResult.Value);
            }
            else
            {
                _logger.LogWarning($"Failed to create reservation: {reservationResult.Error.Message}");
            }

            if (currentBatch.Count >= ReservationBatchSize || i == ReservationsCount - 1)
            {
                await _dbContext.Reservations.AddRangeAsync(currentBatch);
                await _dbContext.SaveChangesAsync();

                allReservations.AddRange(currentBatch);
                _logger.LogInformation($"Saved batch of {currentBatch.Count} reservations. Total: {allReservations.Count}");

                currentBatch.Clear();
            }
        }

        _logger.LogInformation($"Successfully seeded {allReservations.Count} reservations.");
    }
}