using Microsoft.AspNetCore.Mvc;
using ReservationService.Application.Events;
using ReservationService.Application.Events.Queries;
using ReservationService.Contracts.Events;

namespace ReservationService.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    [HttpGet("/{eventId:guid}")]
    public async Task<ActionResult<GetEventDto>> GetByIdAsync(
        [FromRoute] Guid eventId,
        [FromServices] GetEventByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetEventByIdRequest(eventId), cancellationToken);

        return Ok(result);
    }
}