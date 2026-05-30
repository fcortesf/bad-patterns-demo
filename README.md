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

## Demo inicial

El primer endpoint parece un caso de uso normal de Minimal APIs:

```http
POST /events
```

Por debajo llama a un servicio de aplicacion que usa un calculador de datos del evento. Ese calculador es el smell intencionado: concentra queries, una llamada externa y un procedimiento almacenado legacy simulado que esconde mas lecturas internas.

Puedes ver el coste acumulado con:

```http
GET /diagnostics/operation-costs
```

Y resetearlo con:

```http
DELETE /diagnostics/operation-costs
```
