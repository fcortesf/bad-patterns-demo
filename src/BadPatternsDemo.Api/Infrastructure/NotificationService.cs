public sealed class NotificationService(OperationDiagnostics diagnostics)
{
    public Task SendEventCreatedAsync(CreatedEvent createdEvent, CancellationToken cancellationToken)
    {
        diagnostics.CountNotificationSent();

        return Task.CompletedTask;
    }

    public Task SendEventsCreatedAsync(IEnumerable<CreatedEvent> createdEvents, CancellationToken cancellationToken)
    {
        foreach (var _ in createdEvents)
        {
            diagnostics.CountNotificationSent();
        }

        return Task.CompletedTask;
    }
}
