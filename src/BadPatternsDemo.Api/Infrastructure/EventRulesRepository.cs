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

    public Task<IReadOnlyDictionary<string, EventRuleSet>> GetRulesAsync(
        IEnumerable<string> eventTypes,
        CancellationToken cancellationToken)
    {
        diagnostics.CountRuleQuery();

        var rules = eventTypes
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                eventType => eventType,
                CreateRules,
                StringComparer.OrdinalIgnoreCase);

        return Task.FromResult<IReadOnlyDictionary<string, EventRuleSet>>(rules);
    }

    private static EventRuleSet CreateRules(string eventType) =>
        eventType.ToUpperInvariant() switch
        {
            "WORKSHOP" => new EventRuleSet(eventType, 40, true),
            "WEBINAR" => new EventRuleSet(eventType, 500, false),
            "CONFERENCE" => new EventRuleSet(eventType, 100, true),
            _ => new EventRuleSet(eventType, 25, true)
        };
}
