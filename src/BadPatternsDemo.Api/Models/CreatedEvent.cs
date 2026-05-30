public sealed record CreatedEvent(
    Guid EventId,
    string CustomerId,
    string EventType,
    DateOnly EventDate,
    int ExpectedAttendees,
    decimal EstimatedCost,
    string ApprovalStatus,
    IReadOnlyCollection<string> AppliedFlags,
    DateTimeOffset CreatedAt);
