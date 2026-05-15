using Microsoft.AspNetCore.Mvc;
using ReservationService.Application.Reservations;
using ReservationService.Application.Reservations.Commands;
using ReservationService.Contracts;
using ReservationService.Contracts.Reservations;

namespace ReservationService.Api.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> ReserveAsync(
        [FromBody] ReserveRequest request,
        [FromServices] ReserveHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error.Message);

        return Ok(result.Value);
    }
    
    [HttpPost]
    public async Task<IActionResult> ReserveAdjacentAsync(
        [FromBody] ReserveAdjacentSeatsRequest request,
        [FromServices] ReserveAdjacentSeatsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error.Message);

        return Ok(result.Value);
    }
}