public sealed class PricingRepository(OperationDiagnostics diagnostics)
{
    public Task<PricingProfile> GetPricingAsync(
        string eventType,
        string customerSegment,
        CancellationToken cancellationToken)
    {
        diagnostics.CountPricingQuery();

        var pricing = eventType.ToUpperInvariant() switch
        {
            "WORKSHOP" => new PricingProfile(eventType, 1500m, 45m),
            "WEBINAR" => new PricingProfile(eventType, 700m, 10m),
            "CONFERENCE" => new PricingProfile(eventType, 8500m, 95m),
            _ => new PricingProfile(eventType, 1000m, 25m)
        };

        if (customerSegment == "Enterprise")
        {
            pricing = pricing with { BasePrice = pricing.BasePrice * 0.90m };
        }

        return Task.FromResult(pricing);
    }

    public Task<IReadOnlyDictionary<(string EventType, string CustomerSegment), PricingProfile>> GetPricingProfilesAsync(
        IReadOnlyCollection<(string EventType, string CustomerSegment)> pricingKeys,
        CancellationToken cancellationToken)
    {
        diagnostics.CountPricingQuery();

        var pricingProfiles = pricingKeys.ToDictionary(
            pricingKey => pricingKey,
            pricingKey => CreatePricingProfile(pricingKey.EventType, pricingKey.CustomerSegment));

        return Task.FromResult<IReadOnlyDictionary<(string EventType, string CustomerSegment), PricingProfile>>(pricingProfiles);
    }

    private static PricingProfile CreatePricingProfile(string eventType, string customerSegment)
    {
        var pricing = eventType.ToUpperInvariant() switch
        {
            "WORKSHOP" => new PricingProfile(eventType, 1500m, 45m),
            "WEBINAR" => new PricingProfile(eventType, 700m, 10m),
            "CONFERENCE" => new PricingProfile(eventType, 8500m, 95m),
            _ => new PricingProfile(eventType, 1000m, 25m)
        };

        if (customerSegment == "Enterprise")
        {
            pricing = pricing with { BasePrice = pricing.BasePrice * 0.90m };
        }

        return pricing;
    }
}
