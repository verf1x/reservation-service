using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using ReservationService.Application.Database;
using ReservationService.Domain;

namespace ReservationService.Infrastructure.Postgres.Database;

public class EfCoreTransaction : ITransactionScope
{
    private readonly IDbContextTransaction _dbContextTransaction;
    private readonly ILogger<EfCoreTransaction> _logger;
    private bool _completed;

    public EfCoreTransaction(IDbContextTransaction dbContextTransaction, ILogger<EfCoreTransaction> logger)
    {
        _dbContextTransaction = dbContextTransaction;
        _logger = logger;
    }
    
    public async Task<UnitResult<Error>> CommitAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContextTransaction.CommitAsync(cancellationToken);
            _completed = true;
            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to commit transaction");
            return UnitResult.Failure(Error.Failure("transaction.commit.failed", "Failed to commit transaction"));
        }
    }

    public async Task<UnitResult<Error>> RollbackAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContextTransaction.RollbackAsync(cancellationToken);
            _completed = true;
            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to rollback transaction");
            return UnitResult.Failure(Error.Failure("transaction.rollback.failed", "Failed to rollback transaction"));
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (!_completed)
        {
            try
            {
                await _dbContextTransaction.RollbackAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to rollback database transaction during dispose");
            }
        }

        await _dbContextTransaction.DisposeAsync();
    }
}