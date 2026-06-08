using Dapper;
using ReservationService.Application.Database;
using ReservationService.Contracts.Events;
using ReservationService.Contracts.Seats;

namespace ReservationService.Application.Events.Queries;

public class GetEventByIdHandlerDapper
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public GetEventByIdHandlerDapper(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<GetEventDto?> HandleAsync(GetEventByIdRequest query, CancellationToken cancellationToken)
    {
        var connection = await _dbConnectionFactory.CreateConnectionAsync(cancellationToken);

        await using var grid = await connection.QueryMultipleAsync(
            """
            SELECT 
                e."Id",
                e.venue_id,
                e."Name",
                e."Date",
                e."Info",
                e."type",
                e."EndDate",
                e."StartDate",
                e."Status",
                ed."Capacity",
                ed."Description",
                COUNT(*) OVER () AS total_seats,
                COUNT(rs.seat_id) OVER () AS reserved_seats,
                COUNT(*) OVER () - COUNT(rs.seat_id) OVER () AS available_seats
                s."id",
                s."venue_id",
                s."row_number",
                s."seat_number",
                rs.seat_id IS NULL AS is_available
            FROM events e 
            JOIN events_details ed ON ed.event_id = e."Id" 
            LEFT JOIN seats s ON e.venue_id = s.venue_id
            LEFT JOIN reservation_seats rs ON rs.seat_id = s.id AND e."Id" = rs.event_id
            WHERE e."Id" = @eventId
            ORDER BY s.row_number, s.seat_number
            """,
            new { eventId = query.EventId });

        var eventDto = await grid.ReadFirstOrDefaultAsync<GetEventDto>();

        if (eventDto is null)
            return null;

        var seats = await grid.ReadAsync<AvailableSeatDto>();
        eventDto.Seats.AddRange(seats);

        return eventDto;
    }

    // public async Task<GetEventDto?> HandleAsync(GetEventByIdRequest query, CancellationToken cancellationToken)
    // {
    //     var connection = await _dbConnectionFactory.CreateConnectionAsync(cancellationToken);
    //
    //     GetEventDto? eventDto = null;
    //
    //     var events = await connection.QueryAsync<GetEventDto, AvailableSeatDto, GetEventDto>(
    //         """
    //         SELECT e."Id",
    //                e.venue_id,
    //                e."Name",
    //                e."Date",
    //                e."Info",
    //                e."type",
    //                e."EndDate",
    //                e."StartDate",
    //                e."Status",
    //                ed."Capacity",
    //                ed."Description",
    //                count(*) OVER () AS total_seats,
    //                count(rs.seat_id) OVER () AS reserved_seats,
    //                count(*) OVER () - count(rs.seat_id) OVER () AS available_seats,
    //                s."id" AS SeatId,
    //                s."venue_id",
    //                s."row_number",
    //                s."seat_number",
    //                rs IS NULL AS is_available
    //         FROM events e 
    //         JOIN events_details ed ON ed.event_id = e."Id" 
    //         JOIN seats s ON e.venue_id = s.venue_id
    //         LEFT JOIN reservation_seats rs ON s.id = rs.seat_id AND e."Id" = rs.event_id
    //         WHERE e."Id" = @eventId
    //         ORDER BY s.row_number, s.seat_number
    //         """,
    //         param: new { eventId = query.EventId },
    //         splitOn: "SeatId",
    //         map: (e, s) =>
    //         {
    //             eventDto ??= e;
    //             eventDto.Seats.Add(s);
    //
    //             return eventDto;
    //         });
    //
    //     return eventDto;
    // }
}