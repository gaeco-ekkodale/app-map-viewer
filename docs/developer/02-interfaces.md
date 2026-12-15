# Interfaces

## Kafka

The server reads three projections with the gaeco projection packages, each into its own tables in
the same transaction as its read position. Login: SASL/OAUTHBEARER with `app-map-viewer` and the
scope `kafka`.

| Package | Topics | Consumer group | Tables |
|---|---|---|---|
| `Gaeco.Graph.Projection` | `ekkodale.gaeco.graph.public.<useCaseId>.current` of each use case assigned to the app | `app-map-viewer.graph` | `graph_*` |
| `Gaeco.UseCase.Projection` | the use cases | `app-map-viewer.usecase` | `usecase_*` |
| `Gaeco.Access.Projection` | classification rights and user groups | `app-map-viewer.access` | `access_*` |

The broker shows the client only the state topics of the use cases assigned to it. A use case whose
topic it no longer sees is hidden: its rows stay but are not served, and `/hubs/buildings` announces
it so the maps refetch. Only a use case that no longer exists loses its rows and markers.

The server writes nothing to Kafka.

## API

Every endpoint but `/health` and the hubs needs a token whose `aud` names `app-map-viewer` (the
PluginHost exchanges the user's token for it). OpenAPI at `/swagger`.

| Endpoint | What |
|---|---|
| `GET /api/minimalbuildings/bounds` | The markers in a viewport |
| `GET /api/minimalbuildings` | All markers the user may see |
| `GET /api/fullbuilding/{id}` | A building's values, by the node id of the building or its address |
| `GET /api/portfoliobuildings/{id}` | The markers of a portfolio's buildings and its buildings without coordinates |
| `/hubs/buildings` | `BuildingsChanged` with the use case whose markers changed; the map refetches its viewport |
| `/hubs/progress` | `ProgressChanged` for the projections `buildings` and `rights` |

Both hubs are anonymous and carry no building data.
