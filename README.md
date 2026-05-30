```markdown
# Bad Patterns Demo

Local repository for demos showing how an API can degrade when bad practices, unnecessary dependencies, or contaminating design decisions are introduced.

## Stack

- .NET 10
- ASP.NET Core Minimal APIs
- OpenAPI in the development environment

## Commands

```bash
dotnet restore
dotnet build
dotnet run --project src/BadPatternsDemo.Api
```

## Initial demo

The first endpoint looks like a normal Minimal APIs use case:

```http
POST /events
```

Under the hood it calls an application service that uses an event data calculator. That calculator is the intentional smell: it concentrates queries, an external call and a simulated legacy stored procedure that hides more internal reads.

You can see the accumulated cost with:

```http
GET /diagnostics/operation-costs
```

And reset it with:

```http
DELETE /diagnostics/operation-costs
```

```
