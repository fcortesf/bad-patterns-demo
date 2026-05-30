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

    public Task<IReadOnlyDictionary<(string CustomerId, DateOnly EventDate), bool>> GetSlotAvailabilityAsync(
        IReadOnlyCollection<(string CustomerId, DateOnly EventDate)> slots,
        CancellationToken cancellationToken)
    {
        if (slots.Count == 0)
        {
            return Task.FromResult<IReadOnlyDictionary<(string CustomerId, DateOnly EventDate), bool>>(
                new Dictionary<(string CustomerId, DateOnly EventDate), bool>());
        }

        diagnostics.CountExternalCalendarCall();

        var availability = slots.ToDictionary(
            slot => slot,
            slot => slot.EventDate.DayOfWeek != DayOfWeek.Sunday);

        return Task.FromResult<IReadOnlyDictionary<(string CustomerId, DateOnly EventDate), bool>>(availability);
    }
}
