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

    private void ReadCustomerHistory(string customerId) =>
        diagnostics.CountHiddenStoredProcedureQuery();

    private void ReadBillingStatus(string customerId) =>
        diagnostics.CountHiddenStoredProcedureQuery();

    private void ReadEventQuota(string customerId, DateOnly eventDate) =>
        diagnostics.CountHiddenStoredProcedureQuery();

    private void ReadComplianceOverrides(string eventType) =>
        diagnostics.CountHiddenStoredProcedureQuery();
}
