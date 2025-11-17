using System.Data;
using CSharpFunctionalExtensions;
using ReservationService.Domain;

namespace ReservationService.Application.Database;

public interface ITransactionManager
{
    Task<Result<ITransactionScope, Error>> BeginTransactionAsync(
        CancellationToken cancellationToken = default,
        IsolationLevel? isolationLevel = null);

    Task<UnitResult<Error>> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}