using System.Data;
using Dapper;
using ReservationService.Application.Database;
using ReservationService.Contracts.Events;

namespace ReservationService.Application.Events.Queries;

public class GetEventsHandlerDapper
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public GetEventsHandlerDapper(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<GetEventsDto> HandleAsync(GetEventsRequest query, CancellationToken cancellationToken)
    {
        var connection = await _dbConnectionFactory.CreateConnectionAsync(cancellationToken);

        var parameters = new DynamicParameters();

        var conditions = new List<string>();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            conditions.Add("e.\"Name\" ILIKE '%' || @search || '%'");
            parameters.Add("search", query.Search, DbType.String);
        }

        if (query.Status.HasValue)
        {
            conditions.Add("e.\"Status\" = @status");
            parameters.Add("status", query.Status, DbType.Int32);
        }

        if (!string.IsNullOrWhiteSpace(query.EventType))
        {
            conditions.Add("e.type = @type");
            parameters.Add("type", query.EventType, DbType.String);
        }

        if (query.DateFrom.HasValue)
        {
            conditions.Add("e.\"Date\" >= @date_from");
            parameters.Add("date_from", query.DateFrom?.ToUniversalTime(), DbType.DateTime);
        }

        if (query.DateTo.HasValue)
        {
            conditions.Add("e.\"EndDate\" <= @date_to");
            parameters.Add("date_to", query.DateTo?.ToUniversalTime(), DbType.DateTime);
        }

        if (query.VenueId.HasValue)
        {
            conditions.Add("e.venue_id = @venue_id");
            parameters.Add("venue_id", query.VenueId, DbType.Guid);
        }

        if (query.MinAvailableSeats.HasValue)
        {
            conditions.Add(
                $"""
                 (SELECT count(*) FROM seats s
                  WHERE s.venue_id = e.venue_id) - COALESCE(
                     (SELECT count(*)
                      FROM reservation_seats rs
                               JOIN reservations r ON rs.reservation_id = r."Id"
                      WHERE rs.event_id = e."Id"
                        AND r."Status" IN (0, 1)), 0) >= @min_available_seats
                 """);
            parameters.Add("min_available_seats", query.MinAvailableSeats, DbType.Int32);
        }

        parameters.Add("offset", (query.Pagination.PageNumber - 1) * query.Pagination.PageSize, DbType.Int32);
        parameters.Add("page_size", query.Pagination.PageSize, DbType.Int32);

        var whereClause = conditions.Count > 0 ? "WHERE " + string.Join("\nAND ", conditions) : string.Empty;

        var orderByField = query.SortBy?.ToLower() switch
        {
            "name" => "\"Name\"",
            "date" => "\"Date\"",
            "type" => "type",
            "status" => "\"Status\"",
            "popularity" => "popularity_percentage",
            _ => "\"Date\""
        };

        var sortDirection = query.SortDirection?.Equals("desc", StringComparison.CurrentCultureIgnoreCase) == true
            ? "DESC"
            : "ASC";

        var orderByClause = $"ORDER BY {orderByField} {sortDirection}";

        long? totalCount = null;

        var events = await connection.QueryAsync<EventDto, long, EventDto>(
            $"""
             WITH events_stats AS (SELECT e."Id",
                                          e.venue_id,
                                          e."Name",
                                          e."Date",
                                          e."StartDate",
                                          e."EndDate",
                                          e."Info",
                                          e."type",
                                          e."Status",
                                          ed."Capacity",
                                          ed."Description",

                                          (SELECT count(*)
                                           FROM seats s
                                           WHERE s.venue_id = e.venue_id) AS TotalSeats,

                                          (SELECT count(*)
                                           FROM reservation_seats rs
                                                    JOIN reservations r ON rs.reservation_id = r."Id"
                                           WHERE rs.event_id = e."Id"
                                             AND r."Status" IN (0, 1))    AS ReservedSeats,

                                          count(*) OVER ()                AS total_count
                                   FROM events e
                                            JOIN events_details ed ON e."Id" = ed.event_id
                                            {whereClause})
             SELECT "Id",
                    venue_id,
                    "Name",
                    "Date",
                    "StartDate",
                    "EndDate",
                    "Status",
                    type,
                    "Info",
                    "Capacity",
                    "Description",
                    TotalSeats,
                    ReservedSeats,
                    (TotalSeats - ReservedSeats)                        AS AvailableSeats,
                    round(ReservedSeats::decimal / TotalSeats * 100, 2) AS popularity_percentage,
                    total_count
             FROM events_stats
             {orderByClause}
             LIMIT @page_size OFFSET @offset
             """,
            splitOn: "total_count",
            param: parameters,
            map: (e, tc) =>
            {
                totalCount ??= tc;
                return e;
            });

        return new GetEventsDto(events.ToList(), totalCount ?? 0);
    }
}