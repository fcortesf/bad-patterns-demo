public sealed class EventApplicationService(
    EventDataCalculatorService calculator,
    EventRepository events,
    NotificationService notifications)
{
    public async Task<CreateEventsBulkResponse> CreateEventsBulkAsync(
        CreateEventsBulkRequest request,
        CancellationToken cancellationToken)
    {
        var created = new List<CreateEventsBulkCreatedItem>();
        var failed = new List<CreateEventsBulkFailedItem>();

        var eventRequests = request.Events ?? [];
        var index = 0;

        foreach (var eventRequest in eventRequests)
        {
            var validationError = ValidateCreateEventRequest(eventRequest);

            if (validationError is not null)
            {
                failed.Add(new CreateEventsBulkFailedItem(
                    index,
                    eventRequest.CustomerId,
                    eventRequest.EventType,
                    validationError));

                index++;
                continue;
            }

            var response = await CreateEventAsync(eventRequest, cancellationToken);

            created.Add(new CreateEventsBulkCreatedItem(
                index,
                response.EventId,
                response.CustomerId,
                response.EventType,
                response.EventDate,
                response.EstimatedCost,
                response.ApprovalStatus,
                response.AppliedFlags));

            index++;
        }

        return new CreateEventsBulkResponse(created, failed);
    }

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

    private static string? ValidateCreateEventRequest(CreateEventRequest request)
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
}
