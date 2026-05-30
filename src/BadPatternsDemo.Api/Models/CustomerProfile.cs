public sealed record CustomerProfile(
    string CustomerId,
    string Segment,
    decimal MonthlySpend,
    bool IsPriority);
