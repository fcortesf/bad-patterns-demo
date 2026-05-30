public sealed record EventRuleSet(
    string EventType,
    int MaxAttendeesWithoutApproval,
    bool RequiresCalendarValidation);
