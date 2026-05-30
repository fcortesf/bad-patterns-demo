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
}
