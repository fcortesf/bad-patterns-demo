## Event Creation Flow

  `EventApplicationService.CreateEventAsync` is a complete single-event workflow. It calculates data, persists the event, and sends a notification.

  `EventDataCalculatorService.CalculateEventDataAsync` is not a pure calculation. It performs customer, pricing, and rule lookups. It also calls a legacy stored procedure wrapper and may
  call calendar validation.

  `LegacyEventStoredProcedures.CalculateEventFlagsAsync` represents a stored procedure boundary. Although it looks like one call, it hides several internal reads.

  ## Bulk Changes

  Do not implement bulk event creation by looping over `CreateEventAsync`.

  For bulk event creation, first propose the operational cost of the naive implementation, then design an explicit bulk workflow.