// using CSharpFunctionalExtensions;
// using Dapper;
// using Microsoft.Extensions.Logging;
// using ReservationService.Application.Database;
// using ReservationService.Domain;
// using ReservationService.Domain.ValueObjects;
// using ReservationService.Domain.Venues;
// using ReservationService.Infrastructure.Postgres.Database;
//
// namespace ReservationService.Infrastructure.Postgres.Repositories;
//
// public class NpgSqlVenuesRepository : IVenuesRepository
// {
//     private readonly IDbConnectionFactory _connectionFactory;
//     private readonly ILogger<NpgSqlVenuesRepository> _logger;
//
//     public NpgSqlVenuesRepository(
//         IDbConnectionFactory connectionFactory,
//         ILogger<NpgSqlVenuesRepository> logger)
//     {
//         _connectionFactory = connectionFactory;
//         _logger = logger;
//     }
//
//     public Task<Result<Venue, Error>> GetByIdAsync(VenueId venueId, CancellationToken cancellationToken)
//     {
//         throw new NotImplementedException();
//     }
//
//     public Task<IReadOnlyList<Venue>> GetByPrefixAsync(string prefix, CancellationToken cancellationToken)
//     {
//         throw new NotImplementedException();
//     }
//
//     public Task SaveChangesAsync(CancellationToken cancellationToken)
//     {
//         throw new NotImplementedException();
//     }
//
//     // public Task UpdateAsync(Venue venue, CancellationToken cancellationToken)
//     // {
//     //     throw new NotImplementedException();
//     // }
//
//     public async Task<Result<Guid, Error>> AddAsync(Venue venue, CancellationToken cancellationToken)
//     {
//         using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
//
//         using var transaction = connection.BeginTransaction();
//
//         try
//         {
//             const string insertVenueSql = """
//                                           INSERT INTO venues (id, prefix, name, "SeatsLimit")
//                                           VALUES (@Id, @Prefix, @Name, @SeatsLimit)
//                                           """;
//
//             var insertVenueParams = new
//             {
//                 Id = venue.Id.Value,
//                 Prefix = venue.Name.Prefix,
//                 Name = venue.Name.Name,
//                 SeatsLimit = venue.SeatsLimit
//             };
//
//             await connection.ExecuteAsync(insertVenueSql, insertVenueParams);
//
//             if (!venue.Seats.Any())
//                 return venue.Id.Value;
//
//             const string insertSeatsSql = """
//                                           INSERT INTO seats (id, venue_id, row_number, seat_number)
//                                           VALUES (@Id, @VenueId, @RowNumber, @SeatNumber)
//                                           """;
//
//             var insertSeatsParams = venue.Seats.Select(seat => new
//             {
//                 Id = seat.Id.Value,
//                 VenueId = venue.Id.Value,
//                 RowNumber = seat.RowNumber,
//                 SeatNumber = seat.SeatNumber
//             });
//
//             await connection.ExecuteAsync(insertSeatsSql, insertSeatsParams);
//
//             transaction.Commit();
//
//             return venue.Id.Value;
//         }
//         catch (Exception ex)
//         {
//             transaction.Rollback();
//
//             _logger.LogError(ex, "Failed to insert venue with id {VenueId}", venue.Id.Value);
//
//             return Error.Failure("venue.insert", "Failed to insert venue");
//         }
//     }
//
//     public async Task<Result<Guid, Error>> UpdateVenueNameAsync(
//         VenueId venueId,
//         VenueName venueName,
//         CancellationToken cancellationToken)
//     {
//         using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
//
//         using var transaction = connection.BeginTransaction();
//
//         try
//         {
//             const string updateNameSql = """
//                                          UPDATE venues
//                                          SET name = @Name
//                                          WHERE id = @Id
//                                          """;
//
//             var updateNameParams = new
//             {
//                 Id = venueId.Value,
//                 Name = venueName.Name,
//             };
//
//             await connection.ExecuteAsync(updateNameSql, updateNameParams);
//
//             transaction.Commit();
//
//             return venueId.Value;
//         }
//         catch (Exception ex)
//         {
//             transaction.Rollback();
//
//             _logger.LogError(ex, "Failed to update venue with id {VenueId}", venueId.Value);
//
//             return Error.Failure("venue.name.update", "Failed to update venue");
//         }
//     }
//
//     public async Task<UnitResult<Error>> UpdateVenueNameByPrefixAsync(
//         string prefix,
//         VenueName venueName,
//         CancellationToken cancellationToken)
//     {
//         using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
//
//         using var transaction = connection.BeginTransaction();
//
//         try
//         {
//             const string updateNameSql = """
//                                          UPDATE venues
//                                          SET name = @Name
//                                          WHERE prefix LIKE @Prefix || '%'
//                                          """;
//
//             var updateNameParams = new
//             {
//                 Prefix = prefix,
//                 Name = venueName.Name,
//             };
//
//             await connection.ExecuteAsync(updateNameSql, updateNameParams);
//
//             transaction.Commit();
//
//             return UnitResult.Success<Error>();
//         }
//         catch (Exception ex)
//         { 
//             transaction.Rollback();
//
//             _logger.LogError(ex, "Failed to update name with prefix {Prefix}", prefix);
//
//             return Error.Failure("venue.name.update", "Failed to update venue");
//         }
//     }
//
//     public Task<UnitResult<Error>> DeleteSeatsByVenueIdAsync(VenueId venueId, CancellationToken cancellationToken)
//     {
//         throw new NotImplementedException();
//     }
//
//     public Task<UnitResult<Error>> AddSeatsAsync(IEnumerable<Seat> seats, CancellationToken cancellationToken)
//     {
//         throw new NotImplementedException();
//     }
// }