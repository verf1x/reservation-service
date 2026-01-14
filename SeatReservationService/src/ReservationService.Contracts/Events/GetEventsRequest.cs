namespace ReservationService.Contracts.Events;

public record GetEventsRequest(
    string? Search,
    string? EventType,
    DateTime? DateFrom,
    DateTime? DateTo,
    int? Status,
    Guid? VenueId,
    int? MinAvailableSeats, 
    PaginationRequest Pagination,
    string? SortBy = "date",
    string? SortDirection = "asc");

public record PaginationRequest(int PageNumber = 1, int PageSize = 20);