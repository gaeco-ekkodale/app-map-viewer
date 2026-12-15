# Configuration

## Package variables

`_docker/.env.schema.yaml`; locally `_docker/.env` from `.env.example`:

| Variable | What |
|---|---|
| `DOMAIN` | Domain of the environment; the API runs at `map.api.${DOMAIN}` |
| `MOUNT_ROUTE` | Route of the app in the PluginHost, default `/map` |
| `KEYCLOAK_SERVER_HOSTNAME` | Keycloak as the browser reaches it, without scheme (the token issuer) |
| `KEYCLOAK_REALM` | Realm, default `gaeco` |
| `KEYCLOAK_URL` | Keycloak inside the Docker network, for the Kafka login |
| `KEYCLOAK_CLIENT_SECRET` | Secret of the client `app-map-viewer`, set on the client by the platform (`app.client.secret`) |
| `KAFKA_ADDRESS` | Kafka bootstrap address |
| `OTLP_ENDPOINT` | OpenTelemetry endpoint |
| `MAP_POSTGRES_PASSWORD` | Password of the database |
| `IMAGE_BASE_PATH`, `MAP_SERVER_TAG`, `MAP_CLIENT_TAG` | Registry and image tags |
| `STACK_NAME`, `ENVIRONMENT_NETWORK`, `TRAEFIK_NETWORK`, `VOLUME_BASE_PATH` | Local only; set by the AppOrchestrator when deployed |

## Server settings

`Server/Api/appsettings*.json`, overridden by environment variables with `__`:

| Key | What |
|---|---|
| `KEYCLOAK_CLIENT_ID`, `KEYCLOAK_CLIENT_SECRET` | The app's client: Kafka login and the audience of user tokens |
| `Keycloak:ServerUrl`, `Keycloak:Realm` | Token issuer |
| `Database:Host`, `Port`, `Name`, `User`, `Password` | PostgreSQL |
| `Kafka:Address`, `Kafka:TokenEndpoint` | Broker and token endpoint of the Kafka login |
| `OpenTelemetry:OtlpEndpoint` | Telemetry |
| `Guideline:Classifications` | Building and address classification and the property candidates |
| `Relations` | Predicates between address and building |
| `Portfolio:ClassType`, `Portfolio:BuildingRelations` | Portfolio classification and its relations to buildings |

`appsettings.Development.json` points at the local platform (Postgres on 5469, Kafka on 9092,
Keycloak on 9345).

## Client

`Client/.env`, types in `Client/env.d.ts`: `VITE_API_URL` and `VITE_MOUNT_PATH` are
replaced in the built image at container start; `VITE_KEYCLOAK_AUTHORITY` and
`VITE_KEYCLOAK_CLIENT_ID` are used only by `npm run dev`, where `StandaloneApp.tsx` logs in itself
and stands in for the PluginHost. The standalone app also serves a short developer guide at `/guide`.

## Labels

In `_docker/docker-compose.yml`. The server and both client containers carry `app.client=app-map-viewer`; the server also
`app.client.secret` and `app.client.kafka=true`. Each client container's `app.mfe.exposedModule` picks
its module (`App` with the menu entry, `BuildingMap` with `app.mfe.viewer.classifications`), see
[Architecture](01-architecture.md).
