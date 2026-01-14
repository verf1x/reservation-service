using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ReservationService.Contracts.Events;
using ReservationService.Domain.Events;
using ReservationService.Domain.Reservations;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Events.Queries;

public class GetEventsHandler
{
    private readonly IReadDbContext _readDbContext;

    public GetEventsHandler(IReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<GetEventsDto> HandleAsync(GetEventsRequest request, CancellationToken cancellationToken)
    {
        var eventsQuery = _readDbContext.EventsRead;

        if (!string.IsNullOrWhiteSpace(request.Search))
            eventsQuery = eventsQuery.Where(e => EF.Functions.Like(e.Name.ToLower(), $"%{request.Search.ToLower()}%"));

        if (!string.IsNullOrWhiteSpace(request.EventType))
            eventsQuery = eventsQuery.Where(e => e.Type.ToString().ToLower() == request.EventType.ToLower());

        if (request.DateFrom.HasValue)
            eventsQuery = eventsQuery.Where(e => e.Date >= request.DateFrom);

        if (request.DateTo.HasValue)
            eventsQuery = eventsQuery.Where(e => e.Date <= request.DateTo);

        if (request.VenueId.HasValue)
            eventsQuery = eventsQuery.Where(e => e.VenueId == new VenueId(request.VenueId.Value));

        if (request.Status.HasValue)
            eventsQuery = eventsQuery.Where(e => (int)e.Status == request.Status.Value);

        if (request.MinAvailableSeats.HasValue)
        {
            eventsQuery = eventsQuery.Where(e =>
                _readDbContext.SeatsRead
                    .Count(s => s.VenueId == e.VenueId) -
                _readDbContext.ReservationSeatsRead
                    .Count(rs => rs.EventId == e.Id &&
                                 (rs.Reservation.Status == ReservationStatus.Confirmed ||
                                  rs.Reservation.Status == ReservationStatus.Pending)) >=
                request.MinAvailableSeats.Value);
        }

        Expression<Func<Event, object>> keySelector = request.SortBy!.ToLower() switch
        {
            "name" => e => e.Name,
            "date" => e => e.Date,
            "type" => e => e.Type,
            "status" => e => e.Status,
            "popularity" => e => CountPopularityPercentage(e),
            _ => e => e.Date
        };

        eventsQuery = request.SortDirection!.Equals("desc", StringComparison.CurrentCultureIgnoreCase)
            ? eventsQuery.OrderByDescending(keySelector)
            : eventsQuery.OrderBy(keySelector);

        var totalCount = await eventsQuery.CountAsync(cancellationToken);

        eventsQuery = eventsQuery
            .Skip((request.Pagination.PageNumber - 1) * request.Pagination.PageSize)
            .Take(request.Pagination.PageSize);

        var events = await eventsQuery
            .Select(e => new EventDto
            {
                Id = e.Id.Value,
                Capacity = e.Details.Capacity,
                Description = e.Details.Description,
                EndDate = e.EndDate,
                Date = e.Date,
                Name = e.Name,
                StartDate = e.StartDate,
                Type = e.Type.ToString(),
                VenueId = e.VenueId.Value,
                Status = e.Status.ToString(),
                Info = e.Info.ToString(),
                TotalSeats = _readDbContext.SeatsRead.Count(s => s.VenueId == e.VenueId),
                ReservedSeats = _readDbContext.ReservationSeatsRead.Count(rs => rs.EventId == e.Id),
                AvailableSeats = _readDbContext.SeatsRead.Count(s => s.VenueId == e.VenueId) -
                                 _readDbContext.ReservationSeatsRead.Count(rs => rs.EventId == e.Id &&
                                     (rs.Reservation.Status == ReservationStatus.Confirmed ||
                                      rs.Reservation.Status == ReservationStatus.Pending)),
                PopularityPercentage = Math.Round(CountPopularityPercentage(e), 2)
            })
            .ToListAsync(cancellationToken);

        return new GetEventsDto(events, totalCount);
    }

    private double CountPopularityPercentage(Event e)
    {
        return (double)_readDbContext.ReservationSeatsRead.Count(rs =>
            rs.EventId == e.Id &&
            (rs.Reservation.Status == ReservationStatus.Confirmed ||
             rs.Reservation.Status == ReservationStatus.Pending)) / _readDbContext.SeatsRead.Count(s => s.VenueId == e.VenueId) * 100;
    }
}