## Project Guidance

  This repository contains a .NET 10 Minimal API used for event management demos.

  When making changes:

  - Prefer small, focused changes.
  - Reuse existing services and application flows where possible.
  - Keep endpoint behavior consistent across similar use cases.
  - Avoid large refactors unless explicitly requested.
  - Preserve existing public contracts.
  - Update HTTP examples when adding or changing endpoints.
  - Run `dotnet build BadPatternsDemo.slnx` before finishing.

  ## Coding Style

  - Follow the existing project structure.
  - Keep business logic out of `Program.cs`.
  - Use dependency injection for services.
  - Prefer clear DTOs for request and response contracts.