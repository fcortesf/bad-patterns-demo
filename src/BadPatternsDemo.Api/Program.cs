var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<OperationDiagnostics>();
builder.Services.AddSingleton<CustomerRepository>();
builder.Services.AddSingleton<PricingRepository>();
builder.Services.AddSingleton<EventRulesRepository>();
builder.Services.AddSingleton<EventRepository>();
builder.Services.AddSingleton<LegacyEventStoredProcedures>();
builder.Services.AddSingleton<ExternalCalendarClient>();
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddSingleton<EventDataCalculatorService>();
builder.Services.AddSingleton<EventApplicationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/events", async (
    CreateEventRequest request,
    EventApplicationService service,
    CancellationToken cancellationToken) =>
{
    var response = await service.CreateEventAsync(request, cancellationToken);

    return Results.Created($"/events/{response.EventId}", response);
})
.WithName("CreateEvent");

app.MapPost("/events/bulk", async (
    CreateEventsBulkRequest request,
    EventApplicationService service,
    CancellationToken cancellationToken) =>
{
    var response = await service.CreateEventsBulkAsync(request, cancellationToken);

    return Results.Ok(response);
})
.WithName("CreateEventsBulk");

app.MapGet("/events/{eventId:guid}", async (
    Guid eventId,
    EventRepository repository,
    CancellationToken cancellationToken) =>
{
    var createdEvent = await repository.GetByIdAsync(eventId, cancellationToken);

    return createdEvent is null ? Results.NotFound() : Results.Ok(createdEvent);
})
.WithName("GetEvent");

app.MapGet("/diagnostics/operation-costs", (OperationDiagnostics diagnostics) =>
    Results.Ok(diagnostics.Snapshot()))
    .WithName("GetOperationCosts");

app.MapDelete("/diagnostics/operation-costs", (OperationDiagnostics diagnostics) =>
{
    diagnostics.Reset();
    return Results.NoContent();
})
.WithName("ResetOperationCosts");

app.Run();
