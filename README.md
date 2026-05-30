# Bad Patterns Demo

Repositorio local para demos sobre como una API puede degradarse cuando se introducen malas practicas, dependencias innecesarias o decisiones de diseno contaminantes.

## Stack

- .NET 10
- ASP.NET Core Minimal APIs
- OpenAPI en entorno de desarrollo

## Comandos

```bash
dotnet restore
dotnet build
dotnet run --project src/BadPatternsDemo.Api
```

El endpoint inicial generado por el template esta disponible en:

```http
GET /weatherforecast
```
