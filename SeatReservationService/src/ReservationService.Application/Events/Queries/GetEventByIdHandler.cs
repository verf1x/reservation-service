using Microsoft.EntityFrameworkCore;
using ReservationService.Contracts.Events;
using ReservationService.Contracts.Seats;
using ReservationService.Domain.Events;

namespace ReservationService.Application.Events.Queries;

public class GetEventByIdHandler
{
    private readonly IReadDbContext _readDbContext;

    public GetEventByIdHandler(IReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    // public async Task<GetEventDto?> HandleAsync(GetEventByIdRequest request, CancellationToken cancellationToken)
    // {
    //     return await _readDbContext.EventsRead
    //         .Where(e => e.Id == new EventId(request.EventId))
    //         .Select(e => new GetEventDto
    //         {
    //             Id = e.Id.Value,
    //             Capacity = e.Details.Capacity,
    //             Description = e.Details.Description,
    //             EndDate = e.EndDate,
    //             Date = e.Date,
    //             StartDate = e.StartDate,
    //             Type = e.Type.ToString(),
    //             VenueId = e.VenueId.Value,
    //             Status = e.Status.ToString(),
    //             Info = e.Info.ToString(),
    //             Seats = _readDbContext.SeatsRead
    //                 .Where(s => s.VenueId == e.VenueId)
    //                 .OrderBy(s => s.RowNumber)
    //                 .ThenBy(s => s.SeatNumber)
    //                 .Select(s => new AvailableSeatDto
    //                 {
    //                     Id = s.Id.Value,
    //                     RowNumber = s.RowNumber,
    //                     SeatNumber = s.SeatNumber,
    //                     VenueId = s.VenueId.Value,
    //                     IsAvailable = !_readDbContext.ReservationSeatsRead.Any(rs => rs.EventId == e.Id && rs.SeatId == s.Id)
    //                 }).ToList()
    //         })
    //         .FirstOrDefaultAsync(cancellationToken);
    // }

    public async Task<GetEventDto?> HandleAsync(GetEventByIdRequest request, CancellationToken cancellationToken)
    {
        return await _readDbContext.EventsRead
            .Where(e => e.Id == new EventId(request.EventId))
            .Select(@event => new GetEventDto
            {
                Id = @event.Id.Value,
                Capacity = @event.Details.Capacity,
                Description = @event.Details.Description,
                EndDate = @event.EndDate,
                Date = @event.Date,
                StartDate = @event.StartDate,
                Type = @event.Type.ToString(),
                VenueId = @event.VenueId.Value,
                Status = @event.Status.ToString(),
                Info = @event.Info.ToString(),
                Seats = (from s in _readDbContext.SeatsRead
                    where s.VenueId == @event.VenueId
                    join rs in _readDbContext.ReservationSeatsRead
                        on new { SeatId = s.Id, EventId = @event.Id }
                        equals new { rs.SeatId, rs.EventId } into reservations
                    from r in reservations.DefaultIfEmpty()
                    where @event.Id == new EventId(request.EventId)
                    orderby s.RowNumber, s.SeatNumber
                    select new AvailableSeatDto
                    {
                        Id = s.Id.Value,
                        RowNumber = s.RowNumber,
                        SeatNumber = s.SeatNumber,
                        VenueId = s.VenueId.Value,
                        IsAvailable = r == null
                    }).ToList(),
                TotalSeats = _readDbContext.SeatsRead.Count(s => s.VenueId == @event.VenueId),
                ReservedSeats = _readDbContext.ReservationSeatsRead.Count(rs => rs.EventId == @event.Id),
                AvailableSeats = _readDbContext.SeatsRead.Count(s => s.VenueId == @event.VenueId) -
                                 _readDbContext.ReservationSeatsRead.Count(rs => rs.EventId == @event.Id),
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}