using Microsoft.AspNetCore.Mvc;
using ReservationService.Application;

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
    }
}
