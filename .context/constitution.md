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