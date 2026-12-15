# Development

The local start is in the [README](../../README.md#develop-locally).

## Database migrations

The server applies the migrations at start. A new one:

```bash
dotnet ef migrations add <Name> --project Server/Infrastructure --startup-project Server/Api
```

## API client

`Client/src/api/` is generated from the server's OpenAPI document; do not edit it. With the server
running on port 5051: `cd Client && npm run generate-client`.

## Tests

`dotnet test Gaeco.MapViewer.sln` runs `Api.Tests` (endpoints with `WebApplicationFactory` and an
in-memory database, handler and options), `Domain.Tests` and `Infrastructure.Tests`; no Docker
needed. `cd Client && npm test` runs the client tests (`node --test`).

## Troubleshooting

- **The map stays empty**: the use case is not assigned to the app, the user's groups have no right
  on the building or coordinate properties, or the buildings have no related address with
  coordinates. `/hubs/progress` and the notice in the client show whether the server is still
  reading.
- **The server image does not build**: `_docker/nuget.config` is missing.
- **Start over**: stop the server and delete the database (`start.bat` offers a clean start); the
  next start reads every topic from the beginning.
