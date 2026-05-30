public sealed class EventApplicationService(
    EventDataCalculatorService calculator,
    EventRepository events,
    NotificationService notifications)
{
    public async Task<CreateEventResponse> CreateEventAsync(
        CreateEventRequest request,
        CancellationToken cancellationToken)
    {
        var calculatedData = await calculator.CalculateEventDataAsync(request, cancellationToken);

        var createdEvent = new CreatedEvent(
            Guid.NewGuid(),
            request.CustomerId,
            request.EventType,
            request.EventDate,
            request.ExpectedAttendees,
            calculatedData.EstimatedCost,
            calculatedData.LegacyFlags.ApprovalStatus,
            calculatedData.LegacyFlags.Flags,
            DateTimeOffset.UtcNow);

        await events.SaveAsync(createdEvent, cancellationToken);
        await notifications.SendEventCreatedAsync(createdEvent, cancellationToken);

        return new CreateEventResponse(
            createdEvent.EventId,
            createdEvent.CustomerId,
            createdEvent.EventType,
            createdEvent.EventDate,
            createdEvent.EstimatedCost,
            createdEvent.ApprovalStatus,
            createdEvent.AppliedFlags);
    }

    public async Task<CreateEventsBulkResponse> CreateEventsBulkAsync(
        CreateEventsBulkRequest request,
        CancellationToken cancellationToken)
    {
        var indexedEvents = (request.Events ?? [])
            .Select((Event, Index) => new IndexedCreateEventRequest(Index, Event))
            .ToArray();

        var failed = new List<BulkFailedEventResponse>();
        var valid = new List<IndexedCreateEventRequest>();

        foreach (var indexedEvent in indexedEvents)
        {
            var validationError = Validate(indexedEvent.Event);
            if (validationError is not null)
            {
                failed.Add(new BulkFailedEventResponse(
                    indexedEvent.Index,
                    indexedEvent.Event.CustomerId ?? string.Empty,
                    indexedEvent.Event.EventType ?? string.Empty,
                    validationError));
                continue;
            }

            valid.Add(indexedEvent);
        }

        var calculatedData = await calculator.CalculateEventDataAsync(
            valid.Select(item => item.Event).ToArray(),
            cancellationToken);

        var createdEvents = valid
            .Select((item, position) =>
            {
                var itemData = calculatedData[position];

                return new IndexedCreatedEvent(
                    item.Index,
                    new CreatedEvent(
                        Guid.NewGuid(),
                        item.Event.CustomerId,
                        item.Event.EventType,
                        item.Event.EventDate,
                        item.Event.ExpectedAttendees,
                        itemData.EstimatedCost,
                        itemData.LegacyFlags.ApprovalStatus,
                        itemData.LegacyFlags.Flags,
                        DateTimeOffset.UtcNow));
            })
            .ToArray();

        await events.SaveManyAsync(createdEvents.Select(item => item.Event), cancellationToken);
        await notifications.SendEventsCreatedAsync(createdEvents.Select(item => item.Event), cancellationToken);

        var created = createdEvents
            .Select(item => new BulkCreatedEventResponse(
                item.Index,
                item.Event.EventId,
                item.Event.CustomerId,
                item.Event.EventType,
                item.Event.EventDate,
                item.Event.EstimatedCost,
                item.Event.ApprovalStatus,
                item.Event.AppliedFlags))
            .ToArray();

        return new CreateEventsBulkResponse(created, failed);
    }

    private static string? Validate(CreateEventRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            return "CustomerId is required.";
        }

        if (string.IsNullOrWhiteSpace(request.EventType))
        {
            return "EventType is required.";
        }

        if (string.IsNullOrWhiteSpace(request.RequestedBy))
        {
            return "RequestedBy is required.";
        }

        if (request.ExpectedAttendees <= 0)
        {
            return "ExpectedAttendees must be greater than 0.";
        }

        return null;
    }

    private sealed record IndexedCreateEventRequest(int Index, CreateEventRequest Event);

    private sealed record IndexedCreatedEvent(int Index, CreatedEvent Event);
}
