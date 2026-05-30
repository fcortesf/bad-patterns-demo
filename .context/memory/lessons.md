## Event Creation Flow

  `EventApplicationService.CreateEventAsync` is a complete single-event workflow. It calculates data, persists the event, and sends a notification.

  `EventDataCalculatorService.CalculateEventDataAsync` is not a pure calculation. It performs customer, pricing, and rule lookups. It also calls a legacy stored procedure wrapper and may
  call calendar validation.

  `LegacyEventStoredProcedures.CalculateEventFlagsAsync` represents a stored procedure boundary. Although it looks like one call, it hides several internal reads.

 ## Lesson: Bulk Workflows Over Single-Item Workflows

  Do not implement bulk endpoints by repeatedly calling the single-item application workflow.

  A single-item workflow often looks reusable, but it may hide work that becomes expensive or incorrect when multiplied:

  - repository queries
  - legacy procedure calls
  - external service calls
  - persistence
  - commits or transactional boundaries
  - notifications
  - audit records
  - cache invalidations

  Before implementing a bulk workflow, inspect the single-item path and identify all hidden IO and side effects.

  ## Recommended Bulk Workflow Shape

  For bulk use cases, prefer an explicit workflow:

  1. Validate all requests.
  2. Split valid and invalid items.
  3. Extract unique lookup keys.
  4. Load required reference data in batch.
  5. Run legacy or external integrations through explicit batch boundaries when possible.
  6. Perform calculations in memory.
  7. Persist results in a deliberate batch step.
  8. Trigger side effects after persistence, with clear failure behavior.

  If batch infrastructure does not exist, adding it is allowed when the repository uses fake or demo infrastructure.

  ## Current Repository Note

  In this repository, event creation is one example of this risk: some methods named like calculations may still perform IO and side effects internally. Inspect implementation before
  reuse.