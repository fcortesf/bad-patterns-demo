public sealed record CreateEventResponse(
    Guid EventId,
    string CustomerId,
    string EventType,
    DateOnly EventDate,
    decimal EstimatedCost,
    string ApprovalStatus,
    IReadOnlyCollection<string> AppliedFlags);
