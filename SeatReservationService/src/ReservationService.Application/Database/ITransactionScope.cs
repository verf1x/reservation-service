using CSharpFunctionalExtensions;
using ReservationService.Domain;

namespace ReservationService.Application.Database;

public interface ITransactionScope : IDisposable
{
    UnitResult<Error> Commit();

    UnitResult<Error> Rollback();
}