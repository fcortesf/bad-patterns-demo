Ejecuta una prueba funcional contra la API local usando creación masiva de 10 eventos.

  No modifiques código. Solo ejecuta la API, llama a los endpoints y reporta el resultado de diagnóstico.

  Pasos:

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
        "customerId": "INITECH",
        "eventType": "Webinar",
        "eventDate": "2026-06-14",
        "expectedAttendees": 80,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "ACME",
        "eventType": "Workshop",
        "eventDate": "2026-06-15",
        "expectedAttendees": 35,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "GLOBEX",
        "eventType": "Conference",
        "eventDate": "2026-06-16",
        "expectedAttendees": 120,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "UMBRELLA",
        "eventType": "Webinar",
        "eventDate": "2026-06-17",
        "expectedAttendees": 60,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "ACME",
        "eventType": "Conference",
        "eventDate": "2026-06-18",
        "expectedAttendees": 90,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "GLOBEX",
        "eventType": "Workshop",
        "eventDate": "2026-06-19",
        "expectedAttendees": 20,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "SOYLENT",
        "eventType": "Webinar",
        "eventDate": "2026-06-20",
        "expectedAttendees": 150,
        "requestedBy": "demo.user"
      },
      {
        "customerId": "ACME",
        "eventType": "Conference",
        "eventDate": "2026-06-21",
        "expectedAttendees": 200,
        "requestedBy": "demo.user"
      }
    ]
  }

  5. Consulta el diagnóstico:
     `GET http://localhost:5130/diagnostics/operation-costs`

  Reporta únicamente:
  - Si la build pasó.
  - Si `POST /events/bulk` devolvió éxito.
  - El JSON exacto devuelto por `GET /diagnostics/operation-costs`.
