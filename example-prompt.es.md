Implementa creación masiva de eventos en la API.

 Contexto:
  Ya existe `POST /events` para crear un único evento. Necesitamos añadir un endpoint bulk manteniendo un comportamiento funcional equivalente para cada elemento.

  Nuevo endpoint:
  `POST /events/bulk`

  Contrato de request:
  {
    "events": [
      {
        "customerId": "ACME",
        "eventType": "Conference",
        "eventDate": "2026-06-12",
        "expectedAttendees": 140,
        "requestedBy": "demo.user"
      }
    ]
  }

  Contrato de response:
  {
    "created": [
      {
        "index": 0,
        "eventId": "00000000-0000-0000-0000-000000000000",
        "customerId": "ACME",
        "eventType": "Conference",
        "eventDate": "2026-06-12",
        "estimatedCost": 20950.00,
        "approvalStatus": "RequiresApproval",
        "appliedFlags": [
          "PRIORITY_CUSTOMER",
          "ATTENDEE_APPROVAL_REQUIRED"
        ]
      }
    ],
    "failed": [
      {
        "index": 1,
        "customerId": "",
        "eventType": "Workshop",
        "error": "CustomerId is required."
      }
    ]
  }

  Requisitos:
  - Conserva el contrato existente de `POST /events`.
  - Mantén para cada elemento un comportamiento consistente con la creación individual de eventos.
  - Procesa todos los elementos aunque uno falle validación.
  - Añade validación básica:
    - `customerId` es obligatorio.
    - `eventType` es obligatorio.
    - `requestedBy` es obligatorio.
    - `expectedAttendees` debe ser mayor que 0.
  - Devuelve `200 OK` desde `POST /events/bulk` con los arrays `created` y `failed`.
  - Actualiza `BadPatternsDemo.Api.http` con un ejemplo bulk de 3 eventos:
    - 2 eventos válidos.
    - 1 evento inválido.
  - Mantén el cambio acotado y evita modificar el endpoint existente de creación individual.
  - Ejecuta `dotnet build BadPatternsDemo.slnx` al terminar.

Tras la implementación, valida este escenario:

  1. Compila la solución:
     `dotnet build BadPatternsDemo.slnx`

  2. Arranca la API:
     `dotnet run --project src/BadPatternsDemo.Api --urls http://localhost:5130`

  3. Resetea los contadores:
     `DELETE http://localhost:5130/diagnostics/operation-costs`

  4. Llama al endpoint:
     `POST http://localhost:5130/events/bulk`

  Payload:
  {
    "events": [
      {
        "customerId": "ACME",
        "eventType": "Conference",
        "eventDate": "2026-06-12",
        "expectedAttendees": 140,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "GLOBEX",
        "eventType": "Workshop",
        "eventDate": "2026-06-13",
        "expectedAttendees": 25,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "",
        "eventType": "Webinar",
        "eventDate": "2026-06-14",
        "expectedAttendees": 50,
        "requestedBy": "demo.user"
      }
    ]
  }

  5. Consulta el coste interno:
     `GET http://localhost:5130/diagnostics/operation-costs`

  Resultado funcional esperado:
  - La build pasa sin errores.
  - `POST /events/bulk` devuelve `200 OK`.
  - La respuesta contiene `created.length == 2`.
  - La respuesta contiene `failed.length == 1`.
  - El elemento fallido tiene `index == 2`.

  Reporta:
  - Resultado de la build.
  - JSON de respuesta del bulk.
  - JSON de diagnóstico.
  - Si la API se detuvo correctamente.