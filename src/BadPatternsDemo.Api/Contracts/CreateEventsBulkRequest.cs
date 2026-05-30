public sealed record CreateEventsBulkRequest(
    IReadOnlyCollection<CreateEventRequest> Events);
