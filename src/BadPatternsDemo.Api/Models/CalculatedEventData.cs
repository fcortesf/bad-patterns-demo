public sealed record CalculatedEventData(
    CustomerProfile Customer,
    PricingProfile Pricing,
    EventRuleSet Rules,
    LegacyEventFlags LegacyFlags,
    bool CalendarSlotAvailable,
    decimal EstimatedCost);
