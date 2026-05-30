public sealed class NotificationService(OperationDiagnostics diagnostics)
{
    public Task SendEventCreatedAsync(CreatedEvent createdEvent, CancellationToken cancellationToken)
    {
        diagnostics.CountNotificationSent();

        return Task.CompletedTask;
    }
}
