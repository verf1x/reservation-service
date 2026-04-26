using Microsoft.AspNetCore.Mvc;
using ReservationService.Application;
using ReservationService.Application.Venues;
using ReservationService.Contracts;

namespace ReservationService.Api.Controllers
{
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
        
        [HttpPatch]
        public async Task<IActionResult> UpdateAsync(
            [FromServices] UpdateVenueNameHandler handler,
            [FromBody] UpdateVenueNameRequest request,
            CancellationToken cancellationToken)
        {
            var result = await handler.HandleAsync(request, cancellationToken);

            return Ok(result.Value);
        }
        
        [HttpPatch("/seats")]
        public async Task<IActionResult> UpdateVenueSeatsAsync(
            [FromServices] UpdateVenueSeatsHandler handler,
            [FromBody] UpdateVenueSeatsRequest request,
            CancellationToken cancellationToken)
        {
            var result = await handler.HandleAsync(request, cancellationToken);

            return Ok(result.Value);
        }
    }
}
