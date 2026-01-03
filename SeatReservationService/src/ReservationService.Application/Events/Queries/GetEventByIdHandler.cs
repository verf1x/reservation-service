using Microsoft.EntityFrameworkCore;
using ReservationService.Contracts.Events;
using ReservationService.Domain.Events;

namespace ReservationService.Application.Events.Queries;

public class GetEventByIdHandler
{
    private readonly IReadDbContext _readDbContext;

    public GetEventByIdHandler(IReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<GetEventDto?> HandleAsync(GetEventByIdRequest request, CancellationToken cancellationToken)
    {
        var @event = await _readDbContext.EventsRead
            .Include(e => e.Details)
            .FirstOrDefaultAsync(e => e.Id == new EventId(request.EventId), cancellationToken);

        if (@event is null)
            return null;

        return new GetEventDto
        {
            Id = @event.Id.Value,
            Capacity = @event.Details.Capacity,
            Description = @event.Details.Description,
            EndDate = @event.EndDate,
            EventDate = @event.Date,
            StartDate = @event.StartDate,
            Type = @event.Type.ToString(),
            VenueId = @event.VenueId.Value,
            Status = @event.Status.ToString(),
            Info = @event.Info.ToString(),
        };
    }
}