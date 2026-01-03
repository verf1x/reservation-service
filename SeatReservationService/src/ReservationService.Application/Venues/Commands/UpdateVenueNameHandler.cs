using CSharpFunctionalExtensions;
using ReservationService.Application.Database;
using ReservationService.Contracts;
using ReservationService.Contracts.Venues;
using ReservationService.Domain;
using ReservationService.Domain.Venues;

namespace ReservationService.Application.Venues;

public sealed class UpdateVenueNameHandler
{
    private readonly IVenuesRepository _venuesRepository;
    private readonly ITransactionManager _transactionManager;

    public UpdateVenueNameHandler(
        IVenuesRepository venuesRepository,
        ITransactionManager transactionManager)
    {
        _venuesRepository = venuesRepository;
        _transactionManager = transactionManager;
    }

    public async Task<Result<Guid, Error>> HandleAsync(
        UpdateVenueNameRequest request,
        CancellationToken cancellationToken)
    {
        var venueId = new VenueId(request.Id);

        var (_, isFailure, venue, error) = await _venuesRepository.GetByIdAsync(venueId, cancellationToken);
        if (isFailure)
            return error;

        venue.UpdateName(request.Name);

        await _transactionManager.SaveChangesAsync(cancellationToken);

        return venueId.Value;
    }
}