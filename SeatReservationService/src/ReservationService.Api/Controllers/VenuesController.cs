using Microsoft.AspNetCore.Mvc;
using ReservationService.Application.Venues;
using ReservationService.Contracts;
using ReservationService.Contracts.Venues;

namespace ReservationService.Api.Controllers;

[Route("api/venues")]
[ApiController]
public class VenuesController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromServices] CreateVenueHandler handler,
        [FromBody] CreateVenueRequest request,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request, cancellationToken);

        return Ok(result.Value);
    }
        
    [HttpPatch("/name")]
    public async Task<IActionResult> UpdateVenueNameAsync(
        [FromServices] UpdateVenueNameHandler handler,
        [FromBody] UpdateVenueNameRequest request,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request, cancellationToken);

        return Ok(result.Value);
    }
    
    [HttpPatch("/name/by-prefix")]
    public async Task<IActionResult> UpdateVenueNameByPrefixAsync(
        [FromServices] UpdateVenueNameByPrefixHandler handler,
        [FromBody] UpdateVenueNameByPrefixRequest request,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request, cancellationToken);

        return Ok();
    }
    
    [HttpPatch("/seats")]
    public async Task<IActionResult> UpdateVenueSeatsAsync(
        [FromServices] UpdateVenueSeatsHandler handler,
        [FromBody] UpdateVenueSeatsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request, cancellationToken);

        return Ok();
    }
}