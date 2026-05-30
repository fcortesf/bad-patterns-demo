public sealed class ExternalCalendarClient(OperationDiagnostics diagnostics)
{
    public Task<bool> IsSlotAvailableAsync(
        string customerId,
        DateOnly eventDate,
        CancellationToken cancellationToken)
    {
        diagnostics.CountExternalCalendarCall();

        var isAvailable = eventDate.DayOfWeek != DayOfWeek.Sunday;

        return Task.FromResult(isAvailable);
    }
}
