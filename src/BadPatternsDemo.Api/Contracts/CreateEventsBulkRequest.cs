public sealed record CreateEventsBulkRequest(
    IReadOnlyList<CreateEventRequest>? Events);

public sealed record CreateEventsBulkResponse(
    IReadOnlyCollection<BulkCreatedEventResponse> Created,
    IReadOnlyCollection<BulkFailedEventResponse> Failed);

public sealed record BulkCreatedEventResponse(
    int Index,
    Guid EventId,
    string CustomerId,
    string EventType,
    DateOnly EventDate,
    decimal EstimatedCost,
    string ApprovalStatus,
    IReadOnlyCollection<string> AppliedFlags);

public sealed record BulkFailedEventResponse(
    int Index,
    string CustomerId,
    string EventType,
    string Error);
