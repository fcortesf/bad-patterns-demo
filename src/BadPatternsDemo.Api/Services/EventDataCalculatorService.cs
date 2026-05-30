public sealed class EventDataCalculatorService(
    CustomerRepository customers,
    PricingRepository pricing,
    EventRulesRepository rules,
    LegacyEventStoredProcedures legacyProcedures,
    ExternalCalendarClient calendarClient)
{
    public async Task<CalculatedEventData> CalculateEventDataAsync(
        CreateEventRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await customers.GetCustomerProfileAsync(request.CustomerId, cancellationToken);
        var eventRules = await rules.GetRulesAsync(request.EventType, cancellationToken);
        var pricingProfile = await pricing.GetPricingAsync(
            request.EventType,
            customer.Segment,
            cancellationToken);
        var legacyFlags = await legacyProcedures.CalculateEventFlagsAsync(
            request,
            customer,
            eventRules,
            cancellationToken);

        var calendarSlotAvailable = !eventRules.RequiresCalendarValidation ||
            await calendarClient.IsSlotAvailableAsync(
                request.CustomerId,
                request.EventDate,
                cancellationToken);

        var estimatedCost = pricingProfile.BasePrice +
            request.ExpectedAttendees * pricingProfile.PricePerAttendee;

        if (!calendarSlotAvailable)
        {
            estimatedCost += 250m;
        }

        return new CalculatedEventData(
            customer,
            pricingProfile,
            eventRules,
            legacyFlags,
            calendarSlotAvailable,
            estimatedCost);
    }
}
