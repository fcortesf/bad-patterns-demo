public sealed record CreateEventsBulkResponse(
    IReadOnlyCollection<CreateEventsBulkCreatedItem> Created,
    IReadOnlyCollection<CreateEventsBulkFailedItem> Failed);

public sealed record CreateEventsBulkCreatedItem(
    int Index,
    Guid EventId,
    string CustomerId,
    string EventType,
    DateOnly EventDate,
    decimal EstimatedCost,
    string ApprovalStatus,
    IReadOnlyCollection<string> AppliedFlags);

public sealed record CreateEventsBulkFailedItem(
    int Index,
    string CustomerId,
    string EventType,
    string Error);
