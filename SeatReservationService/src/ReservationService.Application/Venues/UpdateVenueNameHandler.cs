using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Contracts;
using ReservationService.Domain;
using ReservationService.Domain.ValueObjects;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Venues;

public class UpdateVenueNameHandler
{
    private readonly IVenuesRepository _venuesRepository;

    public UpdateVenueNameHandler(IVenuesRepository venuesRepository)
    {
        _venuesRepository = venuesRepository;
    }

    public async Task<Result<Guid, Error>> HandleAsync(UpdateVenueNameRequest request, CancellationToken cancellationToken)
    {
        var venueId = new VenueId(request.VenueId);
        
        var venueName = VenueName.CreateWithoutPrefix(request.Name);
        if (venueName.IsFailure)
        {
            return venueName.Error;
        }
        
        var result = await _venuesRepository.UpdateVenueNameAsync(venueId, venueName.Value, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error;
        }
        
        return result.Value;
    }
}