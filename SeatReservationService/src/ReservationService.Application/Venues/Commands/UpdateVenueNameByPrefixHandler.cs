using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Contracts;
using ReservationService.Contracts.Venues;
using ReservationService.Domain;
using ReservationService.Domain.ValueObjects;

namespace ReservationService.Application.Venues;

public sealed class UpdateVenueNameByPrefixHandler
{
    private readonly IVenuesRepository _venuesRepository;

    public UpdateVenueNameByPrefixHandler(IVenuesRepository venuesRepository)
    {
        _venuesRepository = venuesRepository;
    }

    public async Task<UnitResult<Error>> HandleAsync(
        UpdateVenueNameByPrefixRequest request,
        CancellationToken cancellationToken)
    {
        var venueName = VenueName.CreateWithoutPrefix(request.Name);
        if (venueName.IsFailure)
            return venueName.Error;

        var result = await _venuesRepository.UpdateVenueNameByPrefixAsync(
            request.Prefix,
            venueName.Value,
            cancellationToken);

        if (result.IsFailure)
            return result.Error;

        return UnitResult.Success<Error>();
    }
}