public sealed class EventRulesRepository(OperationDiagnostics diagnostics)
{
    public Task<EventRuleSet> GetRulesAsync(
        string eventType,
        CancellationToken cancellationToken)
    {
        diagnostics.CountRuleQuery();

        var rules = eventType.ToUpperInvariant() switch
        {
            "WORKSHOP" => new EventRuleSet(eventType, 40, true),
            "WEBINAR" => new EventRuleSet(eventType, 500, false),
            "CONFERENCE" => new EventRuleSet(eventType, 100, true),
            _ => new EventRuleSet(eventType, 25, true)
        };

        return Task.FromResult(rules);
    }
}
