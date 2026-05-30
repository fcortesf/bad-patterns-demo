public sealed record CreateEventRequest(
    string CustomerId,
    string EventType,
    DateOnly EventDate,
    int ExpectedAttendees,
    string RequestedBy);
