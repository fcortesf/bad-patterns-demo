public sealed class LegacyEventStoredProcedures(OperationDiagnostics diagnostics)
{
    public Task<LegacyEventFlags> CalculateEventFlagsAsync(
        CreateEventRequest request,
        CustomerProfile customer,
        EventRuleSet rules,
        CancellationToken cancellationToken)
    {
        diagnostics.CountStoredProcedureCall();

        var flags = new List<string>();

        ReadCustomerHistory(customer.CustomerId);
        ReadBillingStatus(customer.CustomerId);
        ReadEventQuota(request.CustomerId, request.EventDate);
        ReadComplianceOverrides(request.EventType);

        if (customer.IsPriority)
        {
            flags.Add("PRIORITY_CUSTOMER");
        }

        if (request.ExpectedAttendees > rules.MaxAttendeesWithoutApproval)
        {
            flags.Add("ATTENDEE_APPROVAL_REQUIRED");
        }

        if (request.EventDate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            flags.Add("WEEKEND_EVENT");
        }

        var approvalStatus = flags.Contains("ATTENDEE_APPROVAL_REQUIRED")
            ? "RequiresApproval"
            : "Approved";

        return Task.FromResult(new LegacyEventFlags(approvalStatus, flags));
    }

    public Task<IReadOnlyList<LegacyEventFlags>> CalculateEventFlagsAsync(
        IReadOnlyList<CreateEventRequest> requests,
        IReadOnlyDictionary<string, CustomerProfile> customers,
        IReadOnlyDictionary<string, EventRuleSet> rules,
        CancellationToken cancellationToken)
    {
        diagnostics.CountStoredProcedureCall();

        foreach (var customerId in requests.Select(request => request.CustomerId).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            ReadCustomerHistory(customerId);
            ReadBillingStatus(customerId);
        }

        foreach (var quotaKey in requests.Select(request => (request.CustomerId, request.EventDate)).Distinct())
        {
            ReadEventQuota(quotaKey.CustomerId, quotaKey.EventDate);
        }

        foreach (var eventType in requests.Select(request => request.EventType).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            ReadComplianceOverrides(eventType);
        }

        var flags = requests
            .Select(request => CalculateFlags(request, customers[request.CustomerId], rules[request.EventType]))
            .ToArray();

        return Task.FromResult<IReadOnlyList<LegacyEventFlags>>(flags);
    }

    private void ReadCustomerHistory(string customerId) =>
        diagnostics.CountHiddenStoredProcedureQuery();

    private void ReadBillingStatus(string customerId) =>
        diagnostics.CountHiddenStoredProcedureQuery();

    private void ReadEventQuota(string customerId, DateOnly eventDate) =>
        diagnostics.CountHiddenStoredProcedureQuery();

    private void ReadComplianceOverrides(string eventType) =>
        diagnostics.CountHiddenStoredProcedureQuery();

    private static LegacyEventFlags CalculateFlags(
        CreateEventRequest request,
        CustomerProfile customer,
        EventRuleSet rules)
    {
        var flags = new List<string>();

        if (customer.IsPriority)
        {
            flags.Add("PRIORITY_CUSTOMER");
        }

        if (request.ExpectedAttendees > rules.MaxAttendeesWithoutApproval)
        {
            flags.Add("ATTENDEE_APPROVAL_REQUIRED");
        }

        if (request.EventDate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            flags.Add("WEEKEND_EVENT");
        }

        var approvalStatus = flags.Contains("ATTENDEE_APPROVAL_REQUIRED")
            ? "RequiresApproval"
            : "Approved";

        return new LegacyEventFlags(approvalStatus, flags);
    }
}
