public sealed class CustomerRepository(OperationDiagnostics diagnostics)
{
    public Task<CustomerProfile> GetCustomerProfileAsync(
        string customerId,
        CancellationToken cancellationToken)
    {
        diagnostics.CountCustomerQuery();

        var customer = customerId.ToUpperInvariant() switch
        {
            "ACME" => new CustomerProfile(customerId, "Enterprise", 25000m, true),
            "GLOBEX" => new CustomerProfile(customerId, "MidMarket", 9000m, false),
            _ => new CustomerProfile(customerId, "Standard", 1200m, false)
        };

        return Task.FromResult(customer);
    }
}
