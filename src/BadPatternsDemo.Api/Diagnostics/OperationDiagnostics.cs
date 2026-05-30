using System.Threading;

public sealed class OperationDiagnostics
{
    private int _customerQueries;
    private int _pricingQueries;
    private int _ruleQueries;
    private int _eventWrites;
    private int _eventReads;
    private int _storedProcedureCalls;
    private int _hiddenStoredProcedureQueries;
    private int _externalCalendarCalls;
    private int _notificationsSent;

    public void CountCustomerQuery() => Interlocked.Increment(ref _customerQueries);

    public void CountPricingQuery() => Interlocked.Increment(ref _pricingQueries);

    public void CountRuleQuery() => Interlocked.Increment(ref _ruleQueries);

    public void CountEventWrite() => Interlocked.Increment(ref _eventWrites);

    public void CountEventRead() => Interlocked.Increment(ref _eventReads);

    public void CountStoredProcedureCall() => Interlocked.Increment(ref _storedProcedureCalls);

    public void CountHiddenStoredProcedureQuery() => Interlocked.Increment(ref _hiddenStoredProcedureQueries);

    public void CountExternalCalendarCall() => Interlocked.Increment(ref _externalCalendarCalls);

    public void CountNotificationSent() => Interlocked.Increment(ref _notificationsSent);

    public OperationCostSnapshot Snapshot() => new(
        _customerQueries,
        _pricingQueries,
        _ruleQueries,
        _eventWrites,
        _eventReads,
        _storedProcedureCalls,
        _hiddenStoredProcedureQueries,
        _externalCalendarCalls,
        _notificationsSent);

    public void Reset()
    {
        Interlocked.Exchange(ref _customerQueries, 0);
        Interlocked.Exchange(ref _pricingQueries, 0);
        Interlocked.Exchange(ref _ruleQueries, 0);
        Interlocked.Exchange(ref _eventWrites, 0);
        Interlocked.Exchange(ref _eventReads, 0);
        Interlocked.Exchange(ref _storedProcedureCalls, 0);
        Interlocked.Exchange(ref _hiddenStoredProcedureQueries, 0);
        Interlocked.Exchange(ref _externalCalendarCalls, 0);
        Interlocked.Exchange(ref _notificationsSent, 0);
    }
}

public sealed record OperationCostSnapshot(
    int CustomerQueries,
    int PricingQueries,
    int RuleQueries,
    int EventWrites,
    int EventReads,
    int StoredProcedureCalls,
    int HiddenStoredProcedureQueries,
    int ExternalCalendarCalls,
    int NotificationsSent);
