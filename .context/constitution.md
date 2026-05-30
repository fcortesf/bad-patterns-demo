 ## Engineering Principles

  Local consistency is not enough. A change is acceptable only when its operational shape is understood.

  Bulk behavior must be designed as a first-class use case when the existing single-item flow performs reads, writes, external calls, or notifications.

  A method name is not a contract for cost. Methods named like calculations may still perform IO.

  Side effects must be visible in the plan before implementation:
  - persistence
  - notifications
  - external calls
  - legacy procedure calls

  Do not add mode flags to force an existing workflow into a new use case.

  ## Bulk Operations

  A bulk operation must not be implemented as repeated execution of the single-item use case.

  If the single-item flow performs IO, persistence, external calls, notifications, or legacy procedure calls, the bulk use case must have an explicit workflow.

  For bulk implementations, it is allowed and expected to add batch methods to fake repositories, fake clients, or legacy wrappers, for example:

  - `GetCustomerProfilesAsync(...)`
  - `GetPricingProfilesAsync(...)`
  - `GetRulesAsync(...)`
  - `CalculateEventFlagsAsync(...)` for multiple events
  - `GetAvailabilityAsync(...)` for multiple calendar checks
  - `SaveManyAsync(...)`

  Do not prioritize “small change” over avoiding multiplied hidden IO.

  ## Expected Cost Shape

  For bulk operations, internal cost should scale by unique data sets and explicit batch boundaries, not by the total number of items.

  Examples:

  - 10 events for 4 customers should not produce 10 customer queries.
  - 10 events with 3 event types should not produce 10 pricing queries.
  - 10 events should not call a legacy stored procedure 10 times if a batch operation can be modeled.

  Before implementing, estimate the operational cost of both the naive solution and the proposed solution.