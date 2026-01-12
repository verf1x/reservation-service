using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using ReservationService.Application.Database;
using ReservationService.Application.Events.Queries;
using ReservationService.Contracts.Events;

namespace ReservationService.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    // [HttpGet("/{eventId:guid}")]
    // public async Task<ActionResult<GetEventDto>> GetByIdAsync(
    //     [FromRoute] Guid eventId,
    //     [FromServices] GetEventByIdHandler handler,
    //     CancellationToken cancellationToken)
    // {
    //     var result = await handler.HandleAsync(new GetEventByIdRequest(eventId), cancellationToken);
    //
    //     return Ok(result);
    // }
    
    [HttpGet("/{eventId:guid}/dapper")]
    public async Task<ActionResult<GetEventDto>> GetByIdDapperAsync(
        [FromRoute] Guid eventId,
        [FromServices] GetEventByIdHandlerDapper handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetEventByIdRequest(eventId), cancellationToken);

        return Ok(result);
    }
    
    [HttpGet]
    public async Task<ActionResult<GetEventsDto>> GetByIdAsync(
        [FromQuery] GetEventsRequest request,
        [FromServices] GetEventsHandler handler,
        CancellationToken cancellationToken)
    {
        var events = await handler.HandleAsync(request, cancellationToken);

        return Ok(events);
    }
    
    // [HttpGet("/{eventId:guid}/dapper")]
    // public async Task<ActionResult<GetEventDto>> GetByIdDapperAsync(
    //     [FromRoute] Guid eventId,
    //     [FromServices] GetEventByIdHandlerDapper handler,
    //     CancellationToken cancellationToken)
    // {
    //     var result = await handler.HandleAsync(new GetEventByIdRequest(eventId), cancellationToken);
    //
    //     return Ok(result);
    // }
}