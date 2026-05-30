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

    public async Task<IReadOnlyList<CalculatedEventData>> CalculateEventDataAsync(
        IReadOnlyList<CreateEventRequest> requests,
        CancellationToken cancellationToken)
    {
        if (requests.Count == 0)
        {
            return [];
        }

        var customerProfiles = await customers.GetCustomerProfilesAsync(
            requests.Select(request => request.CustomerId).Distinct(StringComparer.OrdinalIgnoreCase),
            cancellationToken);

        var ruleSets = await rules.GetRulesAsync(
            requests.Select(request => request.EventType).Distinct(StringComparer.OrdinalIgnoreCase),
            cancellationToken);

        var pricingKeys = BuildPricingKeys(requests, customerProfiles);
        var pricingProfiles = await pricing.GetPricingProfilesAsync(pricingKeys, cancellationToken);

        var legacyFlags = await legacyProcedures.CalculateEventFlagsAsync(
            requests,
            customerProfiles,
            ruleSets,
            cancellationToken);

        var calendarSlots = requests
            .Where(request => ruleSets[request.EventType].RequiresCalendarValidation)
            .Select(request => (request.CustomerId, request.EventDate))
            .Distinct()
            .ToArray();

        var calendarAvailability = await calendarClient.GetSlotAvailabilityAsync(
            calendarSlots,
            cancellationToken);

        return requests
            .Select((request, index) =>
            {
                var customer = customerProfiles[request.CustomerId];
                var eventRules = ruleSets[request.EventType];
                var pricingProfile = pricingProfiles[(request.EventType, customer.Segment)];
                var calendarSlotAvailable = !eventRules.RequiresCalendarValidation ||
                    calendarAvailability[(request.CustomerId, request.EventDate)];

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
                    legacyFlags[index],
                    calendarSlotAvailable,
                    estimatedCost);
            })
            .ToArray();
    }

    private static IReadOnlyCollection<(string EventType, string CustomerSegment)> BuildPricingKeys(
        IReadOnlyList<CreateEventRequest> requests,
        IReadOnlyDictionary<string, CustomerProfile> customerProfiles)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var keys = new List<(string EventType, string CustomerSegment)>();

        foreach (var request in requests)
        {
            var customer = customerProfiles[request.CustomerId];
            var key = $"{request.EventType}\u001f{customer.Segment}";

            if (seen.Add(key))
            {
                keys.Add((request.EventType, customer.Segment));
            }
        }

        return keys;
    }
}
